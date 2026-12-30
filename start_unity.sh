#!/bin/bash

# Set environment variables
export EMBRACE_TEST_APP_ID="YOUR_APP_ID"
export EMBRACE_TEST_API_TOKEN="YOUR_API_TOKEN"

cd "$(dirname "$0")"

# Use the Unity project and editor version defined by PROJECT in the Makefile.
# Set PROJECT to open a different project in UnityProjects/.
ENV_VARS="$(make --no-print-directory -s github_env_vars)"
PROJECT="$(sed -n 's/^PROJECT=//p' <<< "$ENV_VARS")"
EDITOR_VERSION="$(sed -n 's/^EDITOR_VERSION=//p' <<< "$ENV_VARS")"

# Path to the Unity editor installed by Unity Hub on macOS.
# Set UNITY_PATH to use an editor installed somewhere else.
UNITY_PATH="${UNITY_PATH:-/Applications/Unity/Hub/Editor/$EDITOR_VERSION/Unity.app/Contents/MacOS/Unity}"

# Launch Unity
"$UNITY_PATH" -projectPath "UnityProjects/$PROJECT"
