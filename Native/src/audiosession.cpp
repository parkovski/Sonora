#include <miniaudio.h>
#include "audiosession.h"
#include <cstdint>

using namespace sonora;

namespace {
  struct DeviceEnumData {
    AudioSession *session;
    bool (*cb)(AudioSession *, ma_device_type, const ma_device_info *, void *);
    void *userdata;
  };
}

ma_bool32 AudioSession::device_enum_proc(
  ma_context *ctx, ma_device_type type, const ma_device_info *info, void *data
) {
  auto enum_data = static_cast<DeviceEnumData *>(data);
  return enum_data->cb(enum_data->session, type, info, enum_data->userdata);
}

AudioSession::AudioSession(uint32_t sample_rate, uint32_t frames)
  : _context{}
  , _channels{0}
  , _sample_rate{sample_rate}
  , _frames{frames}
{}

void AudioSession::enum_devices(
  bool (*cb)(AudioSession *session, ma_device_type type,
             const ma_device_info *info, void *data),
  void *data
) {
  DeviceEnumData enum_data{this, cb, data};
  ma_context_enumerate_devices(_context.get(), device_enum_proc, &enum_data);
}

SNRAPI AudioSession *
SnrAudioSessionNew(uint32_t sample_rate, uint32_t frames) {
  return new AudioSession{sample_rate, frames};
}

SNRAPI void SnrAudioSessionFree(AudioSession *session) {
  delete session;
}

SNRAPI void SnrAudioSessionEnumDevices(
  sonora::AudioSession *session,
  bool (*cb)(sonora::AudioSession *session, ma_device_type type,
             const ma_device_info *info, void *data),
  void *data
) {
  session->enum_devices(cb, data);
}

SNRAPI const char *SnrDeviceInfoGetName(const ma_device_info *info) {
  return info->name;
}

SNRAPI uint32_t SnrDeviceInfoGetFormatCount(const ma_device_info *info) {
  return info->nativeDataFormatCount;
}

SNRAPI void SnrDeviceInfoGetFormat(
  const ma_device_info *info, uint32_t n, ma_device_format *format
) {
  *format = info->nativeDataFormats[n];
}
