// Configuración común
let lastScrollTop = 0;
let scrollDirection = 'down';
const galleryRow = document.querySelector('.gallery-section .row');
let isDragging = false;
let startX;
let scrollLeft;

// Funciones de animación
function handleScrollAnimations() {
    const st = window.scrollY || document.documentElement.scrollTop;
    scrollDirection = st > lastScrollTop ? 'down' : 'up';
    lastScrollTop = st <= 0 ? 0 : st;

    // Hero
    const heroSection = document.querySelector('.hero');
    const heroTextElements = document.querySelectorAll('.hero h1, .hero p');
    if (heroSection && heroTextElements.length) {
        const heroHeight = heroSection.offsetHeight;
        const scrollProgress = Math.min(st / (heroHeight * 0.5), 1);
        heroTextElements.forEach(el => {
            el.style.color = `rgba(51, 51, 51, ${1 - scrollProgress})`;
            el.style.transform = `translateY(${scrollProgress * 20}px)`;
        });
    }

    // Galería
    const gallerySection = document.getElementById('galeria');
    if (gallerySection) {
        const galleryTop = gallerySection.getBoundingClientRect().top;
        const offset = window.innerHeight * 0.8;
        if (galleryTop < offset && galleryTop > -gallerySection.offsetHeight) {
            document.querySelectorAll('.gallery-section .scroll-animation').forEach((el, i) => {
                const cls = scrollDirection === 'down' ? 'active-right' : 'active-left';
                el.classList.remove('active-right', 'active-left');
                el.classList.add(cls);
                void el.offsetWidth;
                el.style.transitionDelay = `${i * 0.15}s`;
            });
        }
    }
}

// Carrusel con scroll horizontal
function updateCarouselButtons() {
    if (!galleryRow) return;
    const prev = document.querySelector('.carousel-prev');
    const next = document.querySelector('.carousel-next');
    prev.style.display = galleryRow.scrollLeft > 0 ? 'flex' : 'none';
    next.style.display = galleryRow.scrollLeft + galleryRow.offsetWidth < galleryRow.scrollWidth ? 'flex' : 'none';
}

function scrollCarousel(dir) {
    if (!galleryRow) return;
    const w = document.querySelector('.gallery-item').offsetWidth;
    galleryRow.scrollBy({ left: w * (dir === 'next' ? 1 : -1), behavior: 'smooth' });
    setTimeout(updateCarouselButtons, 300);
}

function handleCarouselAnimations() {
    document.querySelectorAll('.gallery-section img').forEach(img => {
        const r = img.getBoundingClientRect();
        const vis = r.top < window.innerHeight && r.bottom >= 0;
        img.style.transform = vis ? 'scale(0.95)' : 'scale(0.85)';
        img.style.opacity = vis ? '1' : '0.5';
        img.style.transition = 'all 0.4s cubic-bezier(0.4,0,0.2,1)';
    });
}

// Inicialización general
document.addEventListener('DOMContentLoaded', () => {
    // Configuración de la galería
    if (galleryRow) {
        galleryRow.addEventListener('scroll', () => {
            updateCarouselButtons();
            handleCarouselAnimations();
        });

        galleryRow.addEventListener('touchstart', e => {
            isDragging = true;
            startX = e.touches[0].pageX;
            scrollLeft = galleryRow.scrollLeft;
        }, { passive: true });

        galleryRow.addEventListener('touchmove', e => {
            if (!isDragging) return;
            e.preventDefault();
            const x = e.touches[0].pageX;
            galleryRow.scrollLeft = scrollLeft - (x - startX) * 2;
        }, { passive: false });

        galleryRow.addEventListener('touchend', () => {
            isDragging = false;
            setTimeout(updateCarouselButtons, 100);
        });

        galleryRow.addEventListener('wheel', e => {
            e.preventDefault();
            galleryRow.scrollLeft += e.deltaY;
        }, { passive: false });

        document.querySelectorAll('.carousel-prev, .carousel-next').forEach(btn => {
            btn.addEventListener('click', () => scrollCarousel(btn.classList.contains('carousel-next') ? 'next' : 'prev'));
        });
    }

    // Animaciones
    window.addEventListener('scroll', () => {
        requestAnimationFrame(() => {
            handleScrollAnimations();
            handleCarouselAnimations();
        });
    });

    // Galería de imágenes
    document.querySelectorAll('.clickable-img').forEach(img => {
        img.addEventListener('click', function() {
            const modalImg = document.getElementById('imagenAmpliada');
            modalImg.src = this.src;
            new bootstrap.Modal(document.getElementById('imagenModal')).show();
        });
    });

    // Loader
    const loader = document.querySelector('.fullscreen-loader');
    if (loader) {
        setTimeout(() => loader.remove(), 2000);
    }
});