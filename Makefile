PLATFORM = $(shell python3 .github/scripts/vars.py platform)

# The Unity project in UnityProjects/ to build and test with. This is the only
# place the project is defined; CI and the scripts in .github/scripts read it from here.
# CI declares PROJECT as an empty env var before `make github_env_vars` fills it,
# so treat an empty value as unset.
ifeq ($(strip $(PROJECT)),)
PROJECT := 6_LTS
endif

ifeq ($(strip $(EDITOR_VERSION)),)
# If the editor version is not set, default to the editor used by $(PROJECT).
BUILD_TARGET := $(or $(BUILD_TARGET),android)
EDITOR_VERSION = $(shell python3 .github/scripts/vars.py editor-versions --project $(PROJECT) --field version)
EDITOR_CHANGESET = $(shell python3 .github/scripts/vars.py editor-versions --project $(PROJECT) --field changeset)
endif
EXTRA_BUILD_ARGS = $(if $(UNITY_SERIAL),, --skip-license)
EXTRA_INSTALL_ARGS = $(if $(BUILD_TARGET), --module $(BUILD_TARGET),)
EXTRA_TEST_ARGS = $(if $(BUILD_TARGET), --build-target $(BUILD_TARGET),)$(if $(UNITY_SERIAL),, --skip-license)

UNITY_SDK_VERSION = $(shell python3 .github/scripts/vars.py sdk-version)
UNITY_SDK_UNITYPACKAGE = build/EmbraceSDK_$(UNITY_SDK_VERSION).unitypackage

APPLE_SDK_VERSION ?= $(shell python3 .github/scripts/vars.py apple-sdk-version)

.PHONY: build clean editor_versions github_env_vars test test_all version build_source_generator install_ios_dependencies

# Build the Unity package for the Embrace Unity SDK.
build: $(UNITY_SDK_UNITYPACKAGE)

# Build the source generator DLL
build_source_generator:
	dotnet build EmbraceUnitySourceGenerator/EmbraceUnitySourceGenerator.csproj --configuration Release
	cp EmbraceUnitySourceGenerator/bin/Release/netstandard2.0/EmbraceUnitySourceGenerator.dll io.embrace.sdk/Scripts/EmbraceUnitySourceGenerator.dll

# Remove ephemeral build artifacts.
clean:
	-rm -r build

# Print the editor versions for $(PROJECT) as JSON. This is used by the GitHub test workflow.
editor_versions:
	@python3 .github/scripts/vars.py editor-versions --project $(PROJECT)

# Print out environment variables needed by the GitHub build action.
github_env_vars:
	@echo "BUILD_TARGET=$(BUILD_TARGET)"
	@echo "EDITOR_CHANGESET=$(EDITOR_CHANGESET)"
	@echo "EDITOR_VERSION=$(EDITOR_VERSION)"
	@echo "PROJECT=$(PROJECT)"
	@echo "UNITY_SDK_UNITYPACKAGE=$(UNITY_SDK_UNITYPACKAGE)"
	@echo "UNITY_SDK_VERSION=$(UNITY_SDK_VERSION)"

# Install the Unity editor. This is used by the GitHub workflows.
install_editor:
	python3 .github/scripts/unity.py --version "$(EDITOR_VERSION)" install --changeset "$(EDITOR_CHANGESET)" $(EXTRA_INSTALL_ARGS)
# There is currently a bug on Linux where the Android Support package is not
# fully installed. Work around this by manually extracting the package.
ifeq ($(PLATFORM),linux)
ifneq ($(BUILD_TARGET),android)
	@echo "Skipping Android module extraction for non-Android build."
else
	cd /opt/unity/editors/$(EDITOR_VERSION)/Editor/Data/PlaybackEngines/AndroidPlayer && \
		test -e UnityEditor.Android.Extensions.dll || (zcat TargetSupport.pkg.tmp/Payload | cpio -iu)
endif
endif

# Install the Unity Hub, which will be used to install the Unity editor.
# This is used by the GitHub workflows.
install_hub:
ifeq ($(PLATFORM),darwin)
	brew install --cask unity-hub
else ifeq ($(PLATFORM),linux)
	bash .github/scripts/install_hub_linux.sh
else ifeq ($(PLATFORM),win32)
	powershell.exe -ExecutionPolicy Bypass -File .github/scripts/install_hub_windows.ps1
else
	$(error Platform "$(PLATFORM)" not supported)
endif

# Run the Unity tests.
test:
	python3 .github/scripts/unity.py --version "$(EDITOR_VERSION)" test --project "$(PROJECT)" $(EXTRA_TEST_ARGS)

# Uninstall the Unity editor. This is used by the GitHub workflows.
uninstall_editor:
	python3 .github/scripts/unity.py --version "$(EDITOR_VERSION)" uninstall

# Build the Unity package for the Embrace Unity SDK.
$(UNITY_SDK_UNITYPACKAGE): build_source_generator install_ios_dependencies
	python3 .github/scripts/unity.py --version $(EDITOR_VERSION) build --project "$(PROJECT)" $(EXTRA_BUILD_ARGS)
	
# Download the support zile file and extract the run.sh and embrace_symbol_upload.darwin
install_ios_dependencies:
	curl -L -o embrace_support.zip https://downloads.embrace.io/embrace_support.zip
	unzip -o embrace_support.zip "run.sh" "embrace_symbol_upload.darwin" -d io.embrace.sdk/iOS/
	rm embrace_support.zip
