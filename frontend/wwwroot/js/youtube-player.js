// YouTube IFrame API Integration
let youtubePlayer = null;
let isYouTubeAPILoaded = false;

// Load YouTube IFrame API
window.loadYouTubeAPI = function () {
  return new Promise((resolve, reject) => {
    if (isYouTubeAPILoaded) {
      resolve();
      return;
    }

    // Check if script already exists
    if (document.querySelector('script[src*="youtube.com/iframe_api"]')) {
      isYouTubeAPILoaded = true;
      resolve();
      return;
    }

    // Load the YouTube IFrame API
    const script = document.createElement("script");
    script.src = "https://www.youtube.com/iframe_api";
    script.async = true;

    script.onload = () => {
      isYouTubeAPILoaded = true;
      resolve();
    };

    script.onerror = () => {
      reject(new Error("Failed to load YouTube API"));
    };

    document.head.appendChild(script);
  });
};

// Create YouTube player
window.createYouTubePlayer = function (videoId) {
  return new Promise((resolve, reject) => {
    try {
      // Destroy existing player if any
      if (youtubePlayer) {
        youtubePlayer.destroy();
      }

      // Create new player
      youtubePlayer = new YT.Player("youtube-player", {
        height: "0", // Hidden player
        width: "0",
        videoId: videoId,
        playerVars: {
          autoplay: 1,
          controls: 0,
          disablekb: 1,
          enablejsapi: 1,
          fs: 0,
          iv_load_policy: 3,
          modestbranding: 1,
          playsinline: 1,
          rel: 0,
          showinfo: 0,
        },
        events: {
          onReady: function (event) {
            console.log("YouTube player ready");
            resolve();
          },
          onStateChange: function (event) {
            // Handle player state changes
            console.log("YouTube player state changed:", event.data);
          },
          onError: function (event) {
            console.error("YouTube player error:", event.data);
            reject(new Error("YouTube player error: " + event.data));
          },
        },
      });
    } catch (error) {
      console.error("Error creating YouTube player:", error);
      reject(error);
    }
  });
};

// Play YouTube video
window.playYouTubeVideo = function () {
  if (youtubePlayer && youtubePlayer.playVideo) {
    youtubePlayer.playVideo();
  }
};

// Pause YouTube video
window.pauseYouTubeVideo = function () {
  if (youtubePlayer && youtubePlayer.pauseVideo) {
    youtubePlayer.pauseVideo();
  }
};

// Stop YouTube video
window.stopYouTubeVideo = function () {
  if (youtubePlayer && youtubePlayer.stopVideo) {
    youtubePlayer.stopVideo();
  }
};

// Get YouTube player state
window.getYouTubePlayerState = function () {
  if (youtubePlayer && youtubePlayer.getPlayerState) {
    return youtubePlayer.getPlayerState();
  }
  return -1; // Unstarted
};

// Destroy YouTube player
window.destroyYouTubePlayer = function () {
  if (youtubePlayer) {
    youtubePlayer.destroy();
    youtubePlayer = null;
  }
};

// YouTube API ready callback (required by YouTube API)
window.onYouTubeIframeAPIReady = function () {
  console.log("YouTube IFrame API ready");
  isYouTubeAPILoaded = true;
};
