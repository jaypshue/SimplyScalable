// Minimal file picker using the File System Access API
(function () {
    window.filePicker = {
        isSupported: function () {
            return typeof window.showDirectoryPicker === 'function';
        },

        pickDirectory: async function () {
            if (!window.filePicker.isSupported()) {
                return { supported: false };
            }

            try {
                const dirHandle = await window.showDirectoryPicker();
                // For security reasons browsers do not expose full file system paths.
                // We return the directory name which can be used as a friendly value.
                return { supported: true, canceled: false, name: dirHandle.name };
            }
            catch (e) {
                // User cancelled or other error
                if (e && e.name === 'AbortError')
                    return { supported: true, canceled: true };

                return { supported: true, canceled: true, error: e && e.message ? e.message : String(e) };
            }
        }
    };
})();
