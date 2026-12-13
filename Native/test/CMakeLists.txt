add_executable(test
  intervaltree.cpp
  pattern.cpp
  test.cpp
  traits.cpp
)

target_link_libraries(test PRIVATE
  sonoradll
  Catch2::Catch2
  fmt::fmt
  spdlog::spdlog
)

include(CTest)
include(Catch)
catch_discover_tests(test)
