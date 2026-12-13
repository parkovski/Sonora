#pragma once

#include <string>
#include <string_view>

#ifdef __cplusplus
# define SONORA_EXTERN_C extern "C"
#else
# define SONORA_EXTERN_C
#endif

#ifdef SONORA_BUILDING_DLL
# ifdef _MSC_VER
#   define SONORA_PUBLIC __declspec(dllexport)
#   define SONORA_PRIVATE
# else
#   define SONORA_PUBLIC __attribute__((visibility("default")))
#   define SONORA_PRIVATE __attribute__((visibility("hidden")))
# endif
#elif defined(SONORA_DLL)
# ifdef _MSC_VER
#   define SONORA_PUBLIC __declspec(dllimport)
#   define SONORA_PRIVATE
# else
#   define SONORA_PUBLIC __attribute__((visibility("default")))
#   define SONORA_PRIVATE __attribute__((visibility("hidden")))
# endif
#else
# define SONORA_PUBLIC
# define SONORA_PRIVATE
#endif

#define SNRAPI SONORA_EXTERN_C SONORA_PUBLIC
#define SNRPRIVAPI SONORA_EXTERN_C SONORA_PRIVATE

#define SNR_ARRAYLEN(x) ((sizeof x) / (sizeof x[0]))

#include "log.h"

namespace sonora {

struct StringHash {
  using is_transparent = void;

  size_t operator()(const char *s) const noexcept {
    return std::hash<std::string_view>{}(std::string_view{s});
  }

  size_t operator()(std::string_view s) const noexcept {
    return std::hash<std::string_view>{}(s);
  }

  size_t operator()(const std::string &s) const noexcept {
    return std::hash<std::string>{}(s);
  }
};

}
