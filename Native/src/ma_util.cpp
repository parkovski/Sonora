#include "miniaudio.h"
#include "ma_util.h"

using namespace sonora;

ma_error::ma_error(ma_result result)
  : runtime_error{ma_result_description(result)}
  , result{result}
{}

ma_error::ma_error(std::string context, ma_result result)
  : runtime_error{context + ": " + ma_result_description(result)}
  , result{result}
{}

void detail::ma_deleter<ma_device>::operator()(ma_device *device) {
  ma_device_uninit(device);
}

void detail::ma_deleter<ma_context>::operator()(ma_context *context) {
  ma_context_uninit(context);
}

void detail::ma_deleter<ma_rb>::operator()(ma_rb *rb) {
  ma_rb_uninit(rb);
}

void detail::ma_deleter<ma_pcm_rb>::operator()(ma_pcm_rb *pcm_rb) {
  ma_pcm_rb_uninit(pcm_rb);
}
