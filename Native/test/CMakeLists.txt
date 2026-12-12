add_executable(test
  intervaltree.cpp
  test.cpp
  traits.cpp
)

target_link_libraries(test PRIVATE
  sonoradll
  Catch2::Catch2WithMain
)

include(CTest)
include(Catch)
catch_discover_tests(test)
