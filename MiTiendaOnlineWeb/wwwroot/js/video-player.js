const videoController = {
    player: null,
    controls: {},
    settings: { volume: 0.5, playbackRate: 1, isMuted: false, lastVolume: 0.5 },
    isMobile: /Android|webOS|iPhone|iPad|iPod|BlackBerry/i.test(navigator.userAgent),
    isFullscreen: false,

    async loadVideoPlayer() {
        try {
            const res = await fetch('/Home/VideoPlayer');
            if (!res.ok) throw new Error('HTTP error');
            document.getElementById('video-container').innerHTML = await res.text();
            this.initializeVideoControls();
            this.setupEventListeners();
            this.setupQualityControls();
        } catch (e) {
            console.error('Error loading video:', e);
            this.showVideoError();
        }
    },

    initializeVideoControls() {
        this.player = document.getElementById('mainVideoPlayer');
        if (!this.player) return;
        
        const video = this.player.querySelector('video');
        this.controls = {
            video,
            playPause: this.player.querySelector('.play-pause'),
            progressBar: this.player.querySelector('.progress-bar'),
            progressContainer: this.player.querySelector('.progress-container'),
            fullscreenBtn: this.player.querySelector('.fullscreen-toggle'),
            volumeSlider: this.player.querySelector('.volume-slider'),
            timeDisplay: this.player.querySelector('.time-display'),
            qualitySelector: this.player.querySelector('.quality-selector'),
            speedSelector: this.player.querySelector('.speed-selector'),
            loadingSpinner: this.player.querySelector('.loading-spinner')
        };

        if (this.controls.speedSelector) {
            this.controls.speedSelector.style.color = '#000';
            const speedOptions = this.controls.speedSelector.querySelectorAll('option');
            speedOptions.forEach(option => option.style.color = '#000');
        }
        
        video.removeAttribute('autoplay');
        video.controls = false;
        this.initializeVolume();
        this.populateQualityOptions();
    },

    setupEventListeners() {
        const { video, playPause, progressContainer, fullscreenBtn, speedSelector } = this.controls;

        playPause.addEventListener('click', () => this.togglePlayPause());
        video.addEventListener('click', () => this.togglePlayPause());
        
        video.addEventListener('timeupdate', () => this.updateProgress());
        video.addEventListener('progress', () => this.updateBuffer());
        progressContainer.addEventListener('click', e => this.handleSeek(e));
        
        fullscreenBtn.addEventListener('click', () => this.toggleFullscreen());
        video.addEventListener('dblclick', () => this.toggleFullscreen());
        
        this.controls.volumeSlider.addEventListener('input', e => this.setVolume(e.target.value));
        
        if (speedSelector) {
            speedSelector.addEventListener('change', (e) => {
                video.playbackRate = parseFloat(e.target.value);
            });
        }
        
        document.addEventListener('fullscreenchange', () => this.handleFullscreenChange());
        screen.orientation?.addEventListener('change', () => this.adjustVideoLayout());
    },

    setupQualityControls() {
        const { qualitySelector } = this.controls;
        
        qualitySelector.addEventListener('change', () => {
            const quality = qualitySelector.value;
            quality === 'auto' ? this.setupQualityAdaptation() : this.changeQuality(quality);
        });
        
        const conn = navigator.connection || navigator.mozConnection || navigator.webkitConnection;
        conn?.addEventListener('change', () => {
            if (qualitySelector.value === 'auto') this.setupQualityAdaptation();
        });
    },

    populateQualityOptions() {
        const { qualitySelector, video } = this.controls;
        const sources = Array.from(video.querySelectorAll('source'));
        qualitySelector.innerHTML = '<option value="auto">Auto</option>';
        
        sources.forEach(source => {
            const quality = source.dataset.quality;
            if (quality) {
                const option = document.createElement('option');
                option.value = quality;
                option.textContent = quality.toUpperCase();
                qualitySelector.appendChild(option);
            }
        });
    },

    setupQualityAdaptation() {
        const { video, qualitySelector } = this.controls;
        if (qualitySelector.value !== 'auto') return;

        const adaptQuality = () => {
            const sources = Array.from(video.querySelectorAll('source'));
            const screenWidth = window.innerWidth;
            const conn = navigator.connection || { effectiveType: '4g' };
            
            let selectedQuality = '720p';
            if (conn.effectiveType.includes('2g') || conn.saveData) {
                selectedQuality = '360p';
            } else if (screenWidth >= 1920 && conn.effectiveType.includes('4g') ) {
                selectedQuality = '1080p';
            } else if (screenWidth <= 768) {
                selectedQuality = '480p';
            }

            const selectedSource = sources.find(s => s.dataset.quality === selectedQuality);
            if (selectedSource && video.src !== selectedSource.src) {
                this.switchVideoSource(selectedSource);
            }
        };

        window.addEventListener('resize', adaptQuality);
        adaptQuality();
    },

    changeQuality(quality) {
        const { video, qualitySelector } = this.controls;
        const sources = Array.from(video.querySelectorAll('source'));
        const selectedSource = sources.find(s => s.dataset.quality === quality);

        if (selectedSource && video.src !== selectedSource.src) {
            this.switchVideoSource(selectedSource);
            qualitySelector.value = quality;
        }
    },

    switchVideoSource(source) {
        const { video } = this.controls;
        const wasPlaying = !video.paused;
        const currentTime = video.currentTime;

        this.showLoading(true);
        video.src = source.src;
        video.load();
        
        video.onloadeddata = () => {
            video.currentTime = currentTime;
            if (wasPlaying) video.play().catch(() => video.muted = true);
            this.showLoading(false);
        };
        
        video.onerror = () => {
            this.showLoading(false);
            this.showVideoError('Error al cambiar calidad');
            this.setupQualityAdaptation();
        };
    },

    togglePlayPause() {
        const { video, playPause } = this.controls;
        if (video.paused) {
            video.play();
            playPause.innerHTML = '<i class="fas fa-pause"></i>';
        } else {
            video.pause();
            playPause.innerHTML = '<i class="fas fa-play"></i>';
        }
    },

    handleSeek(e) {
        const { video, progressContainer } = this.controls;
        const rect = progressContainer.getBoundingClientRect();
        const pos = (e.clientX || e.touches?.[0].clientX) - rect.left;
        const percent = Math.min(Math.max(pos / rect.width, 0), 1);
        video.currentTime = percent * video.duration;
    },

    toggleFullscreen() {
        if (this.isMobile) {
            this.handleMobileFullscreen();
        } else {
            if (!document.fullscreenElement) {
                this.player.requestFullscreen();
            } else {
                document.exitFullscreen();
            }
        }
    },

    handleMobileFullscreen() {
        const { video } = this.controls;
        if (this.isFullscreen) {
            document.exitFullscreen().catch(() => {});
            screen.orientation?.unlock();
        } else {
            if (video.requestFullscreen) {
                video.requestFullscreen().then(() => {
                    screen.orientation?.lock('landscape');
                }).catch(() => {});
            } else if (video.webkitEnterFullscreen) {
                video.webkitEnterFullscreen();
                screen.orientation?.lock('landscape');
            }
        }
        this.isFullscreen = !this.isFullscreen;
    },

    handleFullscreenChange() {
        this.isFullscreen = !!document.fullscreenElement;
        this.adjustVideoLayout();
    },

    adjustVideoLayout() {
        const { video } = this.controls;
        video.style.objectFit = this.isFullscreen ? 'contain' : 'cover';
    },

    updateProgress() {
        const { video, progressBar } = this.controls;
        const progress = (video.currentTime / video.duration) * 100;
        progressBar.style.width = `${progress}%`;
        this.updateTimeDisplay();
    },

    updateBuffer() {
        const { video } = this.controls;
        if (video.buffered.length > 0) {
            const buffered = video.buffered.end(0);
            const bufferPercent = (buffered / video.duration) * 100;
            this.controls.progressContainer.style.setProperty('--buffer', `${bufferPercent}%`);
        }
    },

    updateTimeDisplay() {
        const { video, timeDisplay } = this.controls;
        const format = sec => {
            const m = Math.floor(sec / 60);
            const s = Math.floor(sec % 60).toString().padStart(2, '0');
            return `${m}:${s}`;
        };
        timeDisplay.textContent = `${format(video.currentTime)} / ${format(video.duration)}`;
    },

    setVolume(value) {
        const { video, volumeSlider } = this.controls;
        video.volume = value;
        volumeSlider.value = value;
        video.muted = (value === 0);
    },

    initializeVolume() {
        const { video, volumeSlider } = this.controls;
        video.volume = 0.5;
        volumeSlider.value = 0.5;
    },

    showLoading(show) {
        const { loadingSpinner } = this.controls;
        if (loadingSpinner) {
            loadingSpinner.style.display = show ? 'block' : 'none';
            this.controls.video.style.opacity = show ? '0.5' : '1';
        }
    },

    showVideoError(message = 'Error al cargar el video') {
        const error = document.createElement('div');
        error.className = 'video-error';
        error.innerHTML = `
            <i class="fas fa-exclamation-triangle"></i>
            ${message}
        `;
        this.player.appendChild(error);
        setTimeout(() => error.remove(), 5000);
    }
};

// Inicialización del reproductor de video
document.addEventListener('DOMContentLoaded', () => {
    videoController.loadVideoPlayer();
});