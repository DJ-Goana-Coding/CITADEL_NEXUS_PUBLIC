// Modular client-side capability probe for graphics, media, audio, and Web3 wallet readiness.
// Strictly read-only: requests no permissions, sends no transactions, stores no keys.
window.nexusCapabilities = (function () {
    return {
        probe: async function () {
            const canvas = document.createElement("canvas");
            const webgl2 = !!(canvas.getContext("webgl2"));
            const webgl = webgl2 || !!(canvas.getContext("webgl"));

            let webgpu = false;
            let gpuAdapter = "none";
            if ("gpu" in navigator) {
                try {
                    const adapter = await navigator.gpu.requestAdapter();
                    if (adapter) {
                        webgpu = true;
                        gpuAdapter = (adapter.info && (adapter.info.description || adapter.info.vendor)) || "available";
                    }
                } catch (_) {
                    webgpu = false;
                }
            }

            const wasm = typeof WebAssembly === "object" && typeof WebAssembly.instantiate === "function";
            const wasmSimd = (() => {
                try {
                    return WebAssembly.validate(new Uint8Array([0,97,115,109,1,0,0,0,1,5,1,96,0,1,123,3,2,1,0,10,10,1,8,0,65,0,253,15,253,98,11]));
                } catch (_) { return false; }
            })();
            const sharedArrayBuffer = typeof SharedArrayBuffer !== "undefined";
            const offscreenCanvas = typeof OffscreenCanvas !== "undefined";
            const webAudio = typeof (window.AudioContext || window.webkitAudioContext) !== "undefined";
            const webCodecs = typeof VideoEncoder !== "undefined" && typeof VideoDecoder !== "undefined";
            const mediaRecorder = typeof MediaRecorder !== "undefined";
            const web3Provider = typeof window.ethereum !== "undefined";
            const stt = !!(window.SpeechRecognition || window.webkitSpeechRecognition);
            const tts = typeof window.speechSynthesis !== "undefined";

            return {
                wasm,
                wasmSimd,
                sharedArrayBuffer,
                webgpu,
                gpuAdapter,
                webgl2,
                webgl,
                offscreenCanvas,
                webAudio,
                webCodecs,
                mediaRecorder,
                web3Provider,
                stt,
                tts,
                hardwareConcurrency: navigator.hardwareConcurrency || 0,
                deviceMemoryGb: navigator.deviceMemory || 0
            };
        }
    };
})();
