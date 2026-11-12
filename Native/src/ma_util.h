#pragma once

#include <memory>
#include <stdexcept>

#ifndef miniaudio_h
typedef int ma_result;
typedef int ma_device_type;
typedef int ma_bool32;
typedef struct ma_device ma_device;
typedef struct ma_device_info ma_device_info;
typedef struct ma_context ma_context;
typedef struct ma_rb ma_rb;
typedef struct ma_pcm_rb ma_pcm_rb;
#endif

namespace sonora {

struct ma_error : std::runtime_error {
  ma_result result;

  explicit ma_error(ma_result result);
  explicit ma_error(std::string context, ma_result result);
};

namespace detail {

template<class T>
struct ma_deleter;

template<>
struct ma_deleter<ma_device> {
  void operator()(ma_device *device);
};

template<>
struct ma_deleter<ma_context> {
  void operator()(ma_context *context);
};

template<>
struct ma_deleter<ma_rb> {
  void operator()(ma_rb *rb);
};

template<>
struct ma_deleter<ma_pcm_rb> {
  void operator()(ma_pcm_rb *pcm_rb);
};

} // namespace detail

template<class T>
using unique_ma_ptr = std::unique_ptr<T, detail::ma_deleter<T>>;

} // namespace sonora
