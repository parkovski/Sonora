#pragma once

#include "sonora.h"
#include <cstdint>
#include <libremidi/libremidi.hpp>
#include <libremidi/port_information.hpp>
#include <mutex>
#include <string_view>
#include <unordered_map>

namespace sonora {

enum class MidiDirection {
  In,
  Out,
};

struct MidiPortInfo {
  char *name;
  char *id;
  uint64_t number;
  const libremidi::port_information *port;
  MidiDirection direction;

  explicit MidiPortInfo(const libremidi::port_information &port_info,
                        MidiDirection direction);

  ~MidiPortInfo();
};

struct MidiState {
  void *_receiver;
  void (*_port_added)(void *receiver, const MidiPortInfo &info);
  void (*_port_removed)(void *receiver, const MidiPortInfo &info);
  libremidi::observer _observer;
  std::mutex _mutex;
  std::unordered_map<
    std::string,
    std::pair<libremidi::input_port, std::unique_ptr<libremidi::midi_in>>,
    StringHash,
    std::equal_to<>
  > _inputs;
  std::unordered_map<
    std::string,
    std::pair<libremidi::output_port, std::unique_ptr<libremidi::midi_out>>,
    StringHash,
    std::equal_to<>
  > _outputs;

  libremidi::observer_configuration get_observer_config();

  void midi_in_callback(const libremidi::message &message);

  bool open_port(MidiDirection direction, std::string_view id);

  void close_port(MidiDirection direction, std::string_view id);

  explicit MidiState(
    void *receiver,
    void (*port_added)(void *receiver, const MidiPortInfo &info),
    void (*port_removed)(void *receiver, const MidiPortInfo &info)
  );
};

} // namespace sonora

SNRAPI sonora::MidiState *SnrMidiStateNew(
  void *receiver,
  void (*port_added)(void *receiver, const sonora::MidiPortInfo &info),
  void (*port_removed)(void *receiver, const sonora::MidiPortInfo &info)
);

SNRAPI void SnrMidiStateFree(sonora::MidiState *state);

SNRAPI void SnrMidiStateListen(sonora::MidiState *state);

SNRAPI bool SnrMidiStateOpenPort(sonora::MidiState *state,
                                 sonora::MidiDirection direction,
                                 const char *id);

SNRAPI void SnrMidiStateClosePort(sonora::MidiState *state,
                                  sonora::MidiDirection direction,
                                  const char *id);
