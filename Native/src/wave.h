#pragma once

#include "sonora.h"
#include <cstdint>

#ifndef DRWAV_VERSION_MAJOR
typedef void drwav;
#endif

SNRAPI drwav *SnrWaveNewFromFile(const char *filename);

SNRAPI void SnrWaveFree(drwav *wave);

SNRAPI uint64_t SnrWaveGetFrames(drwav *wave);

SNRAPI uint32_t SnrWaveGetChannels(drwav *wave);

SNRAPI uint64_t SnrWaveReadFrames(drwav *wave, float *data, uint64_t size);
