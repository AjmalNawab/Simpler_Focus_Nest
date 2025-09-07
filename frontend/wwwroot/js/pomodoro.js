// Pomodoro Timer JavaScript functions

window.playNotificationSound = () => {
  try {
    // Create a simple notification sound using Web Audio API
    const audioContext = new (window.AudioContext ||
      window.webkitAudioContext)();
    const oscillator = audioContext.createOscillator();
    const gainNode = audioContext.createGain();

    oscillator.connect(gainNode);
    gainNode.connect(audioContext.destination);

    // Create a pleasant notification tone
    oscillator.frequency.setValueAtTime(800, audioContext.currentTime);
    oscillator.frequency.setValueAtTime(600, audioContext.currentTime + 0.1);
    oscillator.frequency.setValueAtTime(800, audioContext.currentTime + 0.2);

    gainNode.gain.setValueAtTime(0.3, audioContext.currentTime);
    gainNode.gain.exponentialRampToValueAtTime(
      0.01,
      audioContext.currentTime + 0.5
    );

    oscillator.start(audioContext.currentTime);
    oscillator.stop(audioContext.currentTime + 0.5);
  } catch (error) {
    console.log("Could not play notification sound:", error);
  }
};

window.showNotification = (title, body) => {
  if ("Notification" in window) {
    if (Notification.permission === "granted") {
      new Notification(title, {
        body: body,
        icon: "/favicon.png",
        badge: "/favicon.png",
        tag: "pomodoro-timer",
        requireInteraction: false,
        silent: false,
      });
    } else if (Notification.permission !== "denied") {
      Notification.requestPermission().then((permission) => {
        if (permission === "granted") {
          new Notification(title, {
            body: body,
            icon: "/favicon.png",
            badge: "/favicon.png",
            tag: "pomodoro-timer",
            requireInteraction: false,
            silent: false,
          });
        }
      });
    }
  }
};

// Request notification permission on page load
window.requestNotificationPermission = () => {
  if ("Notification" in window && Notification.permission === "default") {
    Notification.requestPermission();
  }
};

// Initialize notification permission when the page loads
document.addEventListener("DOMContentLoaded", () => {
  window.requestNotificationPermission();
});
