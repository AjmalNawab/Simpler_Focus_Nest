// Music Player JavaScript Functions

window.setAudioSource = (audioElement, sourceUrl) => {
    if (audioElement && sourceUrl) {
        audioElement.src = sourceUrl;
        audioElement.load();
    }
};

window.playAudio = (audioElement) => {
    if (audioElement) {
        audioElement.play().catch(error => {
            console.error('Error playing audio:', error);
        });
    }
};

window.pauseAudio = (audioElement) => {
    if (audioElement) {
        audioElement.pause();
    }
};

window.setAudioVolume = (audioElement, volume) => {
    if (audioElement) {
        audioElement.volume = Math.max(0, Math.min(1, volume));
    }
};

window.getAudioCurrentTime = (audioElement) => {
    return audioElement ? audioElement.currentTime : 0;
};

window.getAudioDuration = (audioElement) => {
    return audioElement ? audioElement.duration : 0;
};

window.seekAudio = (audioElement, time) => {
    if (audioElement && !isNaN(time)) {
        audioElement.currentTime = time;
    }
};

window.getAudioPaused = (audioElement) => {
    return audioElement ? audioElement.paused : true;
};

window.getAudioEnded = (audioElement) => {
    return audioElement ? audioElement.ended : false;
};

// Progress bar click handling
window.handleProgressBarClick = (event, audioElement) => {
    if (!audioElement || !audioElement.duration) return;
    
    const rect = event.target.getBoundingClientRect();
    const clickX = event.clientX - rect.left;
    const width = rect.width;
    const clickTime = (clickX / width) * audioElement.duration;
    
    audioElement.currentTime = clickTime;
};

// Audio event handlers
window.setupAudioEventHandlers = (audioElement, dotNetRef) => {
    if (!audioElement) return;
    
    audioElement.addEventListener('timeupdate', () => {
        if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnTimeUpdate', audioElement.currentTime, audioElement.duration);
        }
    });
    
    audioElement.addEventListener('loadedmetadata', () => {
        if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnLoadedMetadata', audioElement.duration);
        }
    });
    
    audioElement.addEventListener('play', () => {
        if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnPlay');
        }
    });
    
    audioElement.addEventListener('pause', () => {
        if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnPause');
        }
    });
    
    audioElement.addEventListener('ended', () => {
        if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnSongEnded');
        }
    });
    
    audioElement.addEventListener('error', (e) => {
        console.error('Audio error:', e);
        if (dotNetRef) {
            dotNetRef.invokeMethodAsync('OnAudioError', e.message);
        }
    });
};

// Utility functions
window.formatTime = (seconds) => {
    if (isNaN(seconds)) return '00:00';
    
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = Math.floor(seconds % 60);
    
    return `${minutes.toString().padStart(2, '0')}:${remainingSeconds.toString().padStart(2, '0')}`;
};

window.getFileSize = (bytes) => {
    if (bytes === 0) return '0 Bytes';
    
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
};

// Keyboard shortcuts
window.setupKeyboardShortcuts = (dotNetRef) => {
    document.addEventListener('keydown', (event) => {
        // Only handle shortcuts when not typing in input fields
        if (event.target.tagName === 'INPUT' || event.target.tagName === 'TEXTAREA') {
            return;
        }
        
        switch (event.code) {
            case 'Space':
                event.preventDefault();
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync('TogglePlayPause');
                }
                break;
            case 'ArrowLeft':
                event.preventDefault();
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync('PreviousSong');
                }
                break;
            case 'ArrowRight':
                event.preventDefault();
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync('NextSong');
                }
                break;
        }
    });
};

// File validation
window.validateAudioFile = (file) => {
    const allowedTypes = ['audio/mpeg', 'audio/wav', 'audio/mp4', 'audio/aac'];
    const allowedExtensions = ['.mp3', '.wav', '.m4a', '.aac'];
    
    const fileExtension = file.name.toLowerCase().substring(file.name.lastIndexOf('.'));
    
    return allowedTypes.includes(file.type) || allowedExtensions.includes(fileExtension);
};

// Drag and drop handling
window.setupDragAndDrop = (element, dotNetRef) => {
    if (!element) return;
    
    element.addEventListener('dragover', (event) => {
        event.preventDefault();
        element.classList.add('drag-over');
    });
    
    element.addEventListener('dragleave', (event) => {
        event.preventDefault();
        element.classList.remove('drag-over');
    });
    
    element.addEventListener('drop', (event) => {
        event.preventDefault();
        element.classList.remove('drag-over');
        
        const files = event.dataTransfer.files;
        if (files.length > 0) {
            const file = files[0];
            if (window.validateAudioFile(file)) {
                if (dotNetRef) {
                    dotNetRef.invokeMethodAsync('OnFileDropped', file);
                }
            } else {
                alert('Please select a valid audio file (MP3, WAV, M4A, or AAC)');
            }
        }
    });
};
