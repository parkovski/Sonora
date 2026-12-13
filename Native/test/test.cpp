#define CATCH_CONFIG_RUNNER
#include <catch2/catch_all.hpp>
#include "../src/startup.h"

int main(int argc, char *argv[]) {
  SnrStartup();

  Catch::Session session;
  auto result = session.run(argc, argv);

  SnrShutdown();
  return result;
}
