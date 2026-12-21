// Browser-native Web Speech API helper for STT mic input and TTS readback.
// Zero external dependencies, zero API keys, runs purely client-side.
window.citadelVoice = (function () {
    let recognition = null;

    function getRecognitionCtor() {
        return window.SpeechRecognition || window.webkitSpeechRecognition || null;
    }

    return {
        isSttSupported: function () {
            return !!getRecognitionCtor();
        },
        isTtsSupported: function () {
            return typeof window.speechSynthesis !== "undefined";
        },
        startListening: function (dotNetRef) {
            const Ctor = getRecognitionCtor();
            if (!Ctor) {
                return false;
            }
            if (recognition) {
                try { recognition.stop(); } catch (_) { }
            }
            recognition = new Ctor();
            recognition.lang = navigator.language || "en-AU";
            recognition.interimResults = false;
            recognition.maxAlternatives = 1;

            recognition.onresult = function (event) {
                const transcript = event.results && event.results[0] && event.results[0][0]
                    ? event.results[0][0].transcript
                    : "";
                if (transcript) {
                    dotNetRef.invokeMethodAsync("OnVoiceTranscript", transcript);
                }
            };
            recognition.onerror = function (event) {
                dotNetRef.invokeMethodAsync("OnVoiceError", event.error || "mic_error");
            };
            recognition.onend = function () {
                dotNetRef.invokeMethodAsync("OnVoiceEnded");
            };
            recognition.start();
            return true;
        },
        stopListening: function () {
            if (recognition) {
                try { recognition.stop(); } catch (_) { }
                recognition = null;
            }
        },
        speak: function (text) {
            if (typeof window.speechSynthesis === "undefined" || !text) {
                return false;
            }
            window.speechSynthesis.cancel();
            const utter = new SpeechSynthesisUtterance(text);
            utter.lang = navigator.language || "en-AU";
            utter.rate = 1.0;
            window.speechSynthesis.speak(utter);
            return true;
        },
        stopSpeaking: function () {
            if (typeof window.speechSynthesis !== "undefined") {
                window.speechSynthesis.cancel();
            }
        }
    };
})();
