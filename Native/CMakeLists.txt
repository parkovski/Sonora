cmake_minimum_required(VERSION 4.4.4 FATAL_ERROR)

option(BUILD_TESTING "Build tests" OFF)
if(BUILD_TESTING)
  list(APPEND VCPKG_MANIFEST_FEATURES "test")
endif()

project(Sonora LANGUAGES C CXX)

set(Sonora_VERSION_MAJOR 0)
set(Sonora_VERSION_MINOR 1)
set(Sonora_VERSION_PATCH 0)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)
set(CMAKE_CXX_EXTENSIONS OFF)

set(CMAKE_C_STANDARD 11)
set(CMAKE_C_STANDARD_REQUIRED ON)
set(CMAKE_C_EXTENSIONS OFF)

add_compile_options($<$<C_COMPILER_ID:MSVC>:/utf-8>)
add_compile_options($<$<CXX_COMPILER_ID:MSVC>:/utf-8>)

set(CMAKE_RUNTIME_OUTPUT_DIRECTORY "${CMAKE_BINARY_DIR}/bin")
set(CMAKE_LIBRARY_OUTPUT_DIRECTORY "${CMAKE_RUNTIME_OUTPUT_DIRECTORY}")

message(STATUS "BUILD_TESTING = ${BUILD_TESTING}")

find_package(fmt CONFIG REQUIRED)
find_package(spdlog CONFIG REQUIRED)
find_package(libremidi CONFIG REQUIRED)
find_package(libcuckoo CONFIG REQUIRED)
find_path(DRLIBS_INCLUDE_DIRS "dr_flac.h")
find_path(MINIAUDIO_INCLUDE_DIRS "miniaudio.h")

add_subdirectory(src)

if(BUILD_TESTING)
  find_package(Catch2 CONFIG REQUIRED)
  add_subdirectory(test)
endif()
