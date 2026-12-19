#!/bin/bash

set -euo pipefail
shopt -s globstar

RED_COLOR='\033[0;31m'
BLUE_COLOR='\033[0;34m'
NO_COLOR='\033[0m'

info() { echo -e "${BLUE_COLOR}[INFO]${NO_COLOR} $@"; }
error() { echo -e "${RED_COLOR}[ERROR]${NO_COLOR} $@"; }

build_gui() {
  info "Building GUI"
  info "Godot Version"
  godot --version

  info "Download rcedit"
  if [ ! -f "rcedit-x64.exe" ]; then
      wget -O rcedit-x64.exe https://github.com/electron/rcedit/releases/download/v2.0.0/rcedit-x64.exe
  fi

  mkdir -p "$GUI_LINUX_TEMP"
  mkdir -p "$GUI_WINDOWS_TEMP"

  info "Building GUI export for Linux"
  godot --path LibreAutoTile.GUI --verbose --headless --export-release "Linux" "$GUI_LINUX_TEMP"/LibreAutoTile.GUI
  tar -czvf "$EXPORT_OUTPUT"/linux-gui.tar.gz -C "$GUI_LINUX_TEMP" . > /dev/null

  info "Building GUI export for Windows"
  godot --path LibreAutoTile.GUI --verbose --headless --export-release "Windows Desktop" "$GUI_WINDOWS_TEMP"/LibreAutoTile.GUI.exe
  tar -czvf "$EXPORT_OUTPUT"/windows-gui.tar.gz -C "$GUI_WINDOWS_TEMP" . > /dev/null
}

build_libs() {
  info "Building Libraries"
  info "Dotnet Version"
  dotnet --info

  mkdir -p "$LIB_TEMP"

  info "Building libraries"
  rm -rf LibreAutoTile/bin
  rm -rf LibreAutoTile.GodotBindings/bin

  dotnet restore
  dotnet build LibreAutoTile -c Release
  dotnet build LibreAutoTile.GodotBindings -c Release

  find LibreAutoTile/bin/Release/ -type f \( -name "*.dll" -o -name "*.pdb" -o -name "*.json" \) -exec cp {} "$LIB_TEMP/" \;
  find LibreAutoTile.GodotBindings/bin/Release/ -type f \( -name "*.dll" -o -name "*.pdb" -o -name "*.json" \) -exec cp {} "$LIB_TEMP/" \;
  tar -czvf "$EXPORT_OUTPUT"/libs.tar.gz -C "$LIB_TEMP" . > /dev/null
}

run_benchmark() {
  info "Running benchmarks"
  (cd LibreAutoTile.Benchmarks && dotnet run -c Release --filter '*')
}

run_all_tests() {
  info "Running core library tests"
  if ! (cd LibreAutoTile.Tests && dotnet run); then
      error "Core library tests failed"
      exit 1
  fi

  info "Running Godot bindings tests"
  if ! (cd LibreAutoTile.GodotBindings.Tests && ./run-tests.sh); then
      error "Godot bindings tests failed"
      exit 1
  fi
}

check_release_ready() {
  local version="$1"
  if [[ ! "$version" =~ ^[0-9]+\.[0-9]+\.[0-9]+(-[A-Za-z0-9._]+)?$ ]]; then
      error "Usage: $0 --publish <version> (x.x.x or x.x.x-suffix)"
      exit 1
  fi

  if [[ ! -f release-notes.md ]]; then
      error "release-notes.md not found."
      exit 1
  fi

  if ! gh auth status &> /dev/null; then
      error "GitHub CLI (gh) not authenticated."
      exit 1
  fi

  if [[ -n "$(git status --porcelain)" ]]; then
      error "Uncommitted changes found. Commit or stash them to publish a clean version."
      exit 1
  fi

  git fetch --quiet origin
  if ! git rev-parse --quiet --verify "@{u}" > /dev/null; then
      error "Current branch has no upstream. Push it to publish a clean version."
      exit 1
  fi
  if [[ "$(git rev-parse HEAD)" != "$(git rev-parse "@{u}")" ]]; then
      error "HEAD differs from its upstream. Push or pull to publish a clean version."
      exit 1
  fi

  if git rev-parse --quiet --verify "refs/tags/$version" > /dev/null \
      || [[ -n "$(git ls-remote --tags origin "refs/tags/$version")" ]]; then
      error "Tag '$version' already exists."
      exit 1
  fi
}

publish() {
  local version="$1"
  check_release_ready "$version"
  run_all_tests

  rm -rf "$CURRENT_PATH/build"
  mkdir -p "$EXPORT_OUTPUT"
  build_libs
  build_gui

  # CI skips the confirmation prompt
  local confirm="y"
  if [[ "${CI:-}" != "true" ]]; then
      read -p "Tag $(git rev-parse --short HEAD) as '$version' and publish to GitHub? [y/N] " confirm
  fi
  if [[ ! "$confirm" =~ ^[Yy]$ ]]; then
      echo "Aborted."
      exit 1
  fi

  info "Tagging and publishing version $version"
  git tag -a "$version" -m "$version"
  git push origin "$version"
  gh release create "$version" "$EXPORT_OUTPUT"/* --verify-tag --title "$version" --notes-file release-notes.md
}

help() {
  echo "Usage: $0 [--build-gui|--build-libs|--build-all|--run-tests|--run-benchmark|--publish <version>]"
}

if [[ $# -eq 0 ]]; then
    help
    exit 1
fi

CURRENT_PATH=$(pwd)
GUI_LINUX_TEMP="$CURRENT_PATH/build/linux/GUI"
GUI_WINDOWS_TEMP="$CURRENT_PATH/build/windows/GUI"
LIB_TEMP="$CURRENT_PATH/build/libs"
EXPORT_OUTPUT="$CURRENT_PATH/build/export"

case "$1" in
  --build-gui)
    mkdir -p "$EXPORT_OUTPUT"
    build_gui
    ;;
  --build-libs)
    mkdir -p "$EXPORT_OUTPUT"
    build_libs
    ;;
  --build-all)
    mkdir -p "$EXPORT_OUTPUT"
    build_libs
    build_gui
    ;;
  --run-tests)
    run_all_tests
    ;;
  --run-benchmark)
    run_benchmark
    ;;
  --publish)
    publish "${2:-}"
    ;;
  *)
    help
    exit 1
    ;;
esac

info "Exports directory: $EXPORT_OUTPUT"
