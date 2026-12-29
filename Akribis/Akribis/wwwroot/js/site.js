document.addEventListener('DOMContentLoaded', function () {
    const items = document.querySelectorAll('.reveal');
    if ('IntersectionObserver' in window) {
        const io = new IntersectionObserver((entries) => {
            entries.forEach(e => {
                if (e.isIntersecting) {
                    e.target.classList.add('visible');
                    io.unobserve(e.target);
                }
            });
        }, { threshold: 0.12 });
        items.forEach(el => io.observe(el));
    } else {
        items.forEach(el => el.classList.add('visible'));
    }

    document.querySelectorAll('a[href^="#"]').forEach(a => {
        a.addEventListener('click', ev => {
            const t = document.querySelector(a.getAttribute('href'));
            if (t) { ev.preventDefault(); t.scrollIntoView({ behavior: 'smooth', block: 'start' }); }
        });
    });
});