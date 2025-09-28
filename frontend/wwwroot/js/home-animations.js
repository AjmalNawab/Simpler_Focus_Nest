// Home Page Animations and Interactions

// Initialize scroll animations
window.initializeScrollAnimations = function () {
  // Add scroll event listener
  window.addEventListener("scroll", handleScroll);

  // Initial check for elements in viewport
  checkElementsInViewport();

  // Add parallax effect to floating elements
  addParallaxEffect();

  // Add mouse move effects
  addMouseMoveEffects();

  // Add typing effect to hero title
  addTypingEffect();
};

// Handle scroll events for animations
function handleScroll() {
  checkElementsInViewport();
  updateParallax();
}

// Check if elements are in viewport and animate them
function checkElementsInViewport() {
  const elements = document.querySelectorAll(".scroll-animate");

  elements.forEach((element) => {
    const elementTop = element.getBoundingClientRect().top;
    const elementBottom = element.getBoundingClientRect().bottom;
    const windowHeight = window.innerHeight;

    if (elementTop < windowHeight * 0.8 && elementBottom > 0) {
      element.classList.add("animate");
    }
  });
}

// Add parallax effect to floating elements
function addParallaxEffect() {
  const floatingIcons = document.querySelectorAll(".floating-icon");

  floatingIcons.forEach((icon, index) => {
    icon.style.setProperty("--parallax-speed", (index + 1) * 0.5);
  });
}

// Update parallax on scroll
function updateParallax() {
  const scrolled = window.pageYOffset;
  const floatingIcons = document.querySelectorAll(".floating-icon");

  floatingIcons.forEach((icon) => {
    const speed =
      parseFloat(icon.style.getPropertyValue("--parallax-speed")) || 0.5;
    const yPos = -(scrolled * speed);
    icon.style.transform = `translateY(${yPos}px)`;
  });
}

// Add mouse move effects to cards
function addMouseMoveEffects() {
  const cards = document.querySelectorAll(".feature-card, .quick-access-card");

  cards.forEach((card) => {
    card.addEventListener("mousemove", handleCardMouseMove);
    card.addEventListener("mouseleave", handleCardMouseLeave);
  });
}

// Handle mouse move on cards for 3D effect
function handleCardMouseMove(e) {
  const card = e.currentTarget;
  const rect = card.getBoundingClientRect();
  const x = e.clientX - rect.left;
  const y = e.clientY - rect.top;

  const centerX = rect.width / 2;
  const centerY = rect.height / 2;

  const rotateX = (y - centerY) / 10;
  const rotateY = (centerX - x) / 10;

  card.style.transform = `perspective(1000px) rotateX(${rotateX}deg) rotateY(${rotateY}deg) translateZ(20px)`;

  // Add glow effect
  const glow = card.querySelector(".card-hover-effect");
  if (glow) {
    glow.style.background = `radial-gradient(circle at ${x}px ${y}px, rgba(255, 255, 255, 0.1) 0%, transparent 50%)`;
  }
}

// Handle mouse leave on cards
function handleCardMouseLeave(e) {
  const card = e.currentTarget;
  card.style.transform =
    "perspective(1000px) rotateX(0deg) rotateY(0deg) translateZ(0px)";

  const glow = card.querySelector(".card-hover-effect");
  if (glow) {
    glow.style.background = "transparent";
  }
}

// Add typing effect to hero title
function addTypingEffect() {
  const heroTitle = document.querySelector(".hero-title");
  if (!heroTitle) return;

  const text = heroTitle.textContent;
  heroTitle.textContent = "";
  heroTitle.style.borderRight = "3px solid #667eea";

  let i = 0;
  const typeWriter = () => {
    if (i < text.length) {
      heroTitle.textContent += text.charAt(i);
      i++;
      setTimeout(typeWriter, 100);
    } else {
      // Remove cursor after typing is complete
      setTimeout(() => {
        heroTitle.style.borderRight = "none";
      }, 1000);
    }
  };

  // Start typing effect after a delay
  setTimeout(typeWriter, 1000);
}

// Smooth scroll to section
window.scrollToSection = function (sectionId) {
  const element = document.getElementById(sectionId);
  if (element) {
    element.scrollIntoView({
      behavior: "smooth",
      block: "start",
    });
  }
};

// Add ripple effect to buttons
function addRippleEffect() {
  const buttons = document.querySelectorAll(".btn");

  buttons.forEach((button) => {
    button.addEventListener("click", function (e) {
      const ripple = document.createElement("span");
      const rect = button.getBoundingClientRect();
      const size = Math.max(rect.width, rect.height);
      const x = e.clientX - rect.left - size / 2;
      const y = e.clientY - rect.top - size / 2;

      ripple.style.width = ripple.style.height = size + "px";
      ripple.style.left = x + "px";
      ripple.style.top = y + "px";
      ripple.classList.add("ripple");

      button.appendChild(ripple);

      setTimeout(() => {
        ripple.remove();
      }, 600);
    });
  });
}

// Add particle background effect
function addParticleBackground() {
  const canvas = document.createElement("canvas");
  canvas.style.position = "fixed";
  canvas.style.top = "0";
  canvas.style.left = "0";
  canvas.style.width = "100%";
  canvas.style.height = "100%";
  canvas.style.pointerEvents = "none";
  canvas.style.zIndex = "-1";
  canvas.style.opacity = "0.3";

  document.body.appendChild(canvas);

  const ctx = canvas.getContext("2d");
  let particles = [];

  function resizeCanvas() {
    canvas.width = window.innerWidth;
    canvas.height = window.innerHeight;
  }

  function createParticle() {
    return {
      x: Math.random() * canvas.width,
      y: Math.random() * canvas.height,
      vx: (Math.random() - 0.5) * 0.5,
      vy: (Math.random() - 0.5) * 0.5,
      size: Math.random() * 2 + 1,
      opacity: Math.random() * 0.5 + 0.2,
    };
  }

  function initParticles() {
    particles = [];
    for (let i = 0; i < 50; i++) {
      particles.push(createParticle());
    }
  }

  function animateParticles() {
    ctx.clearRect(0, 0, canvas.width, canvas.height);

    particles.forEach((particle) => {
      particle.x += particle.vx;
      particle.y += particle.vy;

      if (particle.x < 0 || particle.x > canvas.width) particle.vx *= -1;
      if (particle.y < 0 || particle.y > canvas.height) particle.vy *= -1;

      ctx.beginPath();
      ctx.arc(particle.x, particle.y, particle.size, 0, Math.PI * 2);
      ctx.fillStyle = `rgba(102, 126, 234, ${particle.opacity})`;
      ctx.fill();
    });

    requestAnimationFrame(animateParticles);
  }

  resizeCanvas();
  initParticles();
  animateParticles();

  window.addEventListener("resize", resizeCanvas);
}

// Add smooth reveal animations
function addRevealAnimations() {
  const observerOptions = {
    threshold: 0.1,
    rootMargin: "0px 0px -50px 0px",
  };

  const observer = new IntersectionObserver((entries) => {
    entries.forEach((entry) => {
      if (entry.isIntersecting) {
        entry.target.classList.add("reveal");
      }
    });
  }, observerOptions);

  const revealElements = document.querySelectorAll(
    ".feature-card, .benefit-item, .quick-access-card"
  );
  revealElements.forEach((el) => observer.observe(el));
}

// Initialize all effects when DOM is loaded
document.addEventListener("DOMContentLoaded", function () {
  // Add ripple effect to buttons
  addRippleEffect();

  // Add particle background
  addParticleBackground();

  // Add reveal animations
  addRevealAnimations();

  // Add smooth hover transitions
  addSmoothHoverTransitions();

  // Add cache busting for CSS
  addCacheBusting();
});

// Add cache busting functionality
function addCacheBusting() {
  // Force reload CSS files
  const links = document.querySelectorAll('link[rel="stylesheet"]');
  links.forEach((link) => {
    const href = link.href;
    if (href.includes("home.css")) {
      const newHref = href.split("?")[0] + "?v=" + Date.now();
      link.href = newHref;
    }
  });
}

// Add global function to force CSS reload
window.forceCSSReload = function () {
  addCacheBusting();
  console.log("CSS cache cleared and reloaded");
};

// Add smooth hover transitions
function addSmoothHoverTransitions() {
  const cards = document.querySelectorAll(".feature-card, .quick-access-card");

  cards.forEach((card) => {
    card.addEventListener("mouseenter", function () {
      this.style.transition = "all 0.3s cubic-bezier(0.4, 0, 0.2, 1)";
    });

    card.addEventListener("mouseleave", function () {
      this.style.transition = "all 0.3s cubic-bezier(0.4, 0, 0.2, 1)";
    });
  });
}

// Add keyboard navigation support
document.addEventListener("keydown", function (e) {
  if (e.key === "Tab") {
    // Add focus styles for accessibility
    document.body.classList.add("keyboard-navigation");
  }
});

document.addEventListener("mousedown", function () {
  document.body.classList.remove("keyboard-navigation");
});

// Add loading animation
window.addEventListener("load", function () {
  document.body.classList.add("loaded");

  // Animate elements on page load
  const animatedElements = document.querySelectorAll(".hero-content > *");
  animatedElements.forEach((el, index) => {
    setTimeout(() => {
      el.style.opacity = "1";
      el.style.transform = "translateY(0)";
    }, index * 200);
  });
});

// Task Management Alert System
function showAlert(title, message, type = "info") {
  // Remove existing alerts
  const existingAlerts = document.querySelectorAll(".custom-alert");
  existingAlerts.forEach((alert) => alert.remove());

  // Create alert element
  const alertDiv = document.createElement("div");
  alertDiv.className = `custom-alert alert alert-${type} alert-dismissible fade show`;
  alertDiv.style.cssText = `
    position: fixed;
    top: 20px;
    right: 20px;
    z-index: 9999;
    min-width: 300px;
    max-width: 400px;
    box-shadow: 0 4px 20px rgba(0,0,0,0.15);
    border-radius: 12px;
    border: none;
    animation: slideInRight 0.3s ease-out;
  `;

  // Set alert content based on type
  let icon = "";
  let bgColor = "";

  switch (type) {
    case "success":
      icon = "✅";
      bgColor = "linear-gradient(135deg, #28a745 0%, #20c997 100%)";
      break;
    case "error":
      icon = "❌";
      bgColor = "linear-gradient(135deg, #dc3545 0%, #e83e8c 100%)";
      break;
    case "warning":
      icon = "⚠️";
      bgColor = "linear-gradient(135deg, #ffc107 0%, #fd7e14 100%)";
      break;
    default:
      icon = "ℹ️";
      bgColor = "linear-gradient(135deg, #17a2b8 0%, #20c997 100%)";
  }

  alertDiv.innerHTML = `
    <div style="background: ${bgColor}; color: white; padding: 1rem; border-radius: 12px 12px 0 0;">
      <h6 class="mb-0">${icon} ${title}</h6>
    </div>
    <div style="padding: 1rem; background: white; border-radius: 0 0 12px 12px;">
      <p class="mb-0 text-muted">${message}</p>
      <button type="button" class="btn-close" data-bs-dismiss="alert" aria-label="Close"></button>
    </div>
  `;

  // Add to page
  document.body.appendChild(alertDiv);

  // Auto-remove after 5 seconds
  setTimeout(() => {
    if (alertDiv.parentNode) {
      alertDiv.style.animation = "slideOutRight 0.3s ease-in";
      setTimeout(() => {
        if (alertDiv.parentNode) {
          alertDiv.remove();
        }
      }, 300);
    }
  }, 5000);

  // Add close button functionality
  const closeBtn = alertDiv.querySelector(".btn-close");
  closeBtn.addEventListener("click", () => {
    alertDiv.style.animation = "slideOutRight 0.3s ease-in";
    setTimeout(() => {
      if (alertDiv.parentNode) {
        alertDiv.remove();
      }
    }, 300);
  });
}

// Add CSS animations for alerts
const style = document.createElement("style");
style.textContent = `
  @keyframes slideInRight {
    from {
      opacity: 0;
      transform: translateX(100%);
    }
    to {
      opacity: 1;
      transform: translateX(0);
    }
  }
  
  @keyframes slideOutRight {
    from {
      opacity: 1;
      transform: translateX(0);
    }
    to {
      opacity: 0;
      transform: translateX(100%);
    }
  }
`;
document.head.appendChild(style);
