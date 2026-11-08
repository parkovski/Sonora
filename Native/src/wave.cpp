// Must come before wave.h so we don't typedef over the type 'drwav'.
#include "dr_wav.h"
#include "wave.h"

#include <cstdlib>

SNRAPI drwav *SnrWaveNewFromFile(const char *filename) {
  drwav *wave = new drwav;
  if (!drwav_init_file(wave, filename, nullptr)) {
    free(wave);
    return nullptr;
  }
  return wave;
}

SNRAPI void SnrWaveFree(drwav *wave) {
  delete wave;
}

SNRAPI uint64_t SnrWaveGetFrames(drwav *wave) {
  return wave->totalPCMFrameCount;
}

SNRAPI uint32_t SnrWaveGetChannels(drwav *wave) {
  return wave->channels;
}

SNRAPI uint64_t SnrWaveReadFrames(drwav *wave, float *data, uint64_t size) {
  return drwav_read_pcm_frames_f32(wave, size / wave->channels, data);
}
