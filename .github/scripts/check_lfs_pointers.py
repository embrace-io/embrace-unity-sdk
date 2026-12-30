#!/usr/bin/env python3
"""Verify that no file in the npm package is a Git LFS pointer.

If the repository is checked out without LFS, files tracked by LFS (such as
Scripts/EmbraceUnitySourceGenerator.dll) are left as small text pointer files.
npm publishes them as-is, which silently breaks features for every consumer.

Takes the path to a JSON file produced by `npm pack --dry-run --json` (or
`npm pack --json`) and the package root directory those paths are relative to.
"""

import json
import sys
from os import path

LFS_POINTER_PREFIX = b"version https://git-lfs.github.com/spec/v1"


def main() -> int:
    if len(sys.argv) != 3:
        print(
            f"usage: {sys.argv[0]} <npm-pack-json-file> <package-root>",
            file=sys.stderr,
        )
        return 2

    with open(sys.argv[1], "r") as f:
        packs = json.load(f)

    package_root = sys.argv[2]
    pointers = []
    for pack in packs:
        for entry in pack["files"]:
            file_path = entry["path"]
            with open(path.join(package_root, file_path), "rb") as f:
                if f.read(len(LFS_POINTER_PREFIX)) == LFS_POINTER_PREFIX:
                    pointers.append(file_path)

    if pointers:
        for file_path in sorted(pointers):
            print(
                f"::error file=io.embrace.sdk/{file_path}::"
                f"{file_path} is a Git LFS pointer, not the real file. "
                "Check out the repository with LFS enabled.",
                file=sys.stderr,
            )
        print(f"{len(pointers)} Git LFS pointer file(s) in package.", file=sys.stderr)
        return 1

    print("No Git LFS pointer files in package.")
    return 0


if __name__ == "__main__":
    sys.exit(main())
