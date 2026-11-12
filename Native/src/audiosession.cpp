#include "audiosession.h"
#include <cstdint>

using namespace sonora;

AudioSession::AudioSession(uint32_t sampleRate, uint32_t frames) {
}

SNRAPI AudioSession *
SnrAudioSessionNew(uint32_t sample_rate, uint32_t frames) {
  return new AudioSession{sample_rate, frames};
}

SNRAPI void SnrAudioSessionFree(AudioSession *session) {
  delete session;
}
