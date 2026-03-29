/**
 * Ursula Audio Recorder
 * Captures audio from the device microphone using the MediaRecorder API.
 * Designed to work on mobile Safari (iPhone) and all modern browsers.
 */
window.UrsulaAudio = (() => {
    let mediaRecorder = null;
    let audioChunks = [];
    let stream = null;

    /**
     * Determine the best supported MIME type for the current browser.
     * Safari on iOS supports mp4/aac; Chrome/Firefox prefer webm/opus.
     */
    function getSupportedMimeType() {
        const types = [
            'audio/webm;codecs=opus',
            'audio/webm',
            'audio/mp4',
            'audio/ogg;codecs=opus',
            'audio/wav',
        ];
        for (const type of types) {
            if (MediaRecorder.isTypeSupported(type)) {
                return type;
            }
        }
        return ''; // Let the browser pick the default
    }

    /**
     * Map a MIME type to a file extension for the Whisper API.
     */
    function getExtension(mimeType) {
        if (mimeType.includes('webm')) return 'webm';
        if (mimeType.includes('mp4')) return 'mp4';
        if (mimeType.includes('ogg')) return 'ogg';
        if (mimeType.includes('wav')) return 'wav';
        return 'webm';
    }

    return {
        /**
         * Start recording audio from the microphone.
         * Returns true if recording started successfully, false otherwise.
         */
        start: async function () {
            try {
                audioChunks = [];
                stream = await navigator.mediaDevices.getUserMedia({
                    audio: {
                        echoCancellation: true,
                        noiseSuppression: true,
                        autoGainControl: true,
                        sampleRate: 16000,
                    }
                });

                const mimeType = getSupportedMimeType();
                const options = mimeType ? { mimeType } : {};
                mediaRecorder = new MediaRecorder(stream, options);

                mediaRecorder.ondataavailable = (event) => {
                    if (event.data.size > 0) {
                        audioChunks.push(event.data);
                    }
                };

                // Collect data every 250ms for near-real-time streaming potential
                mediaRecorder.start(250);
                return true;
            } catch (err) {
                console.error('Ursula: Failed to start recording', err);
                return false;
            }
        },

        /**
         * Stop recording and return the audio data as a base64-encoded string
         * along with the file extension.
         */
        stop: function () {
            return new Promise((resolve) => {
                if (!mediaRecorder || mediaRecorder.state === 'inactive') {
                    resolve(null);
                    return;
                }

                mediaRecorder.onstop = async () => {
                    const mimeType = mediaRecorder.mimeType || 'audio/webm';
                    const ext = getExtension(mimeType);
                    const blob = new Blob(audioChunks, { type: mimeType });
                    const buffer = await blob.arrayBuffer();
                    const bytes = new Uint8Array(buffer);

                    // Convert to base64
                    let binary = '';
                    for (let i = 0; i < bytes.length; i++) {
                        binary += String.fromCharCode(bytes[i]);
                    }
                    const base64 = btoa(binary);

                    // Release the microphone
                    if (stream) {
                        stream.getTracks().forEach(track => track.stop());
                        stream = null;
                    }

                    resolve({ base64, extension: ext });
                };

                mediaRecorder.stop();
            });
        },

        /**
         * Check if the browser supports audio recording.
         */
        isSupported: function () {
            return !!(navigator.mediaDevices && navigator.mediaDevices.getUserMedia);
        },

        /**
         * Check if currently recording.
         */
        isRecording: function () {
            return mediaRecorder !== null && mediaRecorder.state === 'recording';
        }
    };
})();
