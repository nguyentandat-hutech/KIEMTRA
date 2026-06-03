// site.js — Course Registration Application

// Highlight nav link active theo URL
document.addEventListener('DOMContentLoaded', () => {
    const links = document.querySelectorAll('#mainNav .nav-link');
    links.forEach(link => {
        if (link.href === window.location.href) {
            link.classList.add('active');
        }
    });
});
