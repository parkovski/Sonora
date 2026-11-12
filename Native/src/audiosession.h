#pragma once

#include "sonora.h"
#include "ma_util.h"
#include <utility>

namespace sonora {

struct AudioSession {
  static constexpr uint32_t DefaultSampleRate = 48000;
  static constexpr uint32_t DefaultFrames = 512;

private:
  unique_ma_ptr<ma_context> _context;
  uint32_t _channels;
  uint32_t _sample_rate;
  uint32_t _frames;

  static ma_bool32 device_enum_proc(
    ma_context *ctx, ma_device_type type, const ma_device_info *info,
    void *data
  );

public:
  explicit AudioSession(uint32_t sample_rate, uint32_t frames);

  void enum_devices(
    bool (*cb)(AudioSession *session, ma_device_type type,
               const ma_device_info *info, void *data),
    void *data
  );
};

} // namespace sonora

SNRAPI sonora::AudioSession *
SnrAudioSessionNew(uint32_t sample_rate, uint32_t frames);

SNRAPI void SnrAudioSessionFree(sonora::AudioSession *session);

SNRAPI void SnrAudioSessionEnumDevices(
  sonora::AudioSession *session,
  bool (*cb)(sonora::AudioSession *session, ma_device_type type,
             const ma_device_info *info, void *data),
  void *data
);

SNRAPI const char *SnrDeviceInfoGetName(const ma_device_info *info);

SNRAPI uint32_t SnrDeviceInfoGetFormatCount(const ma_device_info *info);

#ifdef miniaudio_h
typedef std::remove_reference_t<
    decltype(*std::declval<ma_device_info>().nativeDataFormats)
  >
  ma_device_format;
#else
typedef struct {
  int format;
  uint32_t channels;
  uint32_t sampleRate;
  uint32_t flags;
} ma_device_format;
#endif

SNRAPI void SnrDeviceInfoGetFormat(
  const ma_device_info *info, uint32_t n, ma_device_format *format
);
