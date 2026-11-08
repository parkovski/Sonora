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
#   define SONORA_VISIBILITY __declspec(dllexport)
# else
#   define SONORA_VISIBILITY __attribute__((visibility("default")))
# endif
#elif defined(SONORA_DLL)
# ifdef _MSC_VER
#   define SONORA_VISIBILITY __declspec(dllimport)
# else
#   define SONORA_VISIBILITY __attribute__((visibility("default")))
# endif
#else
# define SONORA_VISIBILITY
#endif

#define SNRAPI SONORA_EXTERN_C SONORA_VISIBILITY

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
