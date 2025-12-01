/* ==========================================
   APEX IT SOLUTIONS - LAYOUT CONTROLLER
   Handles global UI interactions, GSAP animations,
   and Three.js background rendering.
   ========================================== */

window.addEventListener('load', () => {
    initNavbarAnimations();
    initSilkBackground();
});

/* ------------------------------------------
   NAVBAR ANIMATION LOGIC (GSAP)
   ------------------------------------------ */

/**
 * Initializes hover effects for the pill navigation and handles mobile menu toggling.
 * Uses GSAP for high-performance easing animations.
 */
function initNavbarAnimations() {
    const links = document.querySelectorAll('.pill-link');
    const mobileBtn = document.getElementById('mobileMenuBtn');
    const mobileMenu = document.getElementById('mobileMenuPopover');
    const lines = document.querySelectorAll('.hamburger-line');
    let isMobileOpen = false;

    // Initialize Hover Effects for Desktop Links
    links.forEach((link) => {
        const circle = link.querySelector('.hover-circle');
        const label = link.querySelector('.pill-label');
        const hoverLabel = link.querySelector('.pill-label-hover');

        /**
         * Calculates the geometry required for the hover circle to fully cover
         * the button area from a bottom-center origin point.
         */
        const setup = () => {
            const rect = link.getBoundingClientRect();
            const w = rect.width;
            const h = rect.height;
            if (w === 0) return;

            // Calculate radius required to encompass the rectangle
            const R = ((w * w) / 4 + h * h) / (2 * h);
            const D = (R * 2) + 5;

            gsap.set(circle, {
                width: D, height: D,
                xPercent: -50, y: D
            });
        };

        setup();
        window.addEventListener('resize', setup);

        // Define Animation Timeline
        const tl = gsap.timeline({ paused: true });
        tl.to(circle, { y: 10, duration: 0.5, ease: "power2.out" }, 0);
        tl.to(label, { y: -20, opacity: 0, duration: 0.3 }, 0);
        tl.fromTo(hoverLabel, { y: 20, opacity: 0 }, { y: 0, opacity: 1, duration: 0.3 }, 0);

        link.addEventListener('mouseenter', () => tl.play());
        link.addEventListener('mouseleave', () => tl.reverse());
    });

    // Mobile Menu Toggle Logic
    if (mobileBtn) {
        mobileBtn.addEventListener('click', () => {
            isMobileOpen = !isMobileOpen;
            if (isMobileOpen) {
                mobileMenu.style.display = 'block';
                gsap.fromTo(mobileMenu, { y: -10, opacity: 0 }, { y: 0, opacity: 1, duration: 0.3 });
                gsap.to(lines[0], { rotation: 45, y: 3 });
                gsap.to(lines[1], { rotation: -45, y: -3 });
            } else {
                gsap.to(mobileMenu, {
                    y: -10, opacity: 0, duration: 0.2,
                    onComplete: () => mobileMenu.style.display = 'none'
                });
                gsap.to(lines, { rotation: 0, y: 0 });
            }
        });
    }
}

/* ------------------------------------------
   SILK BACKGROUND RENDERER (Three.js)
   ------------------------------------------ */

/**
 * Renders an interactive WebGL background using a custom shader material
 * to simulate a flowing silk texture.
 */
function initSilkBackground() {
    const container = document.getElementById('canvas-container');
    if (!container) return;

    // Simulation Parameters
    const config = {
        color: "#e5dbd2",
        speed: 1.5,
        scale: 1.5,
        noiseIntensity: 1.2
    };

    const scene = new THREE.Scene();
    const camera = new THREE.OrthographicCamera(-1, 1, 1, -1, 0.1, 10);
    camera.position.z = 1;

    const renderer = new THREE.WebGLRenderer({ alpha: true, antialias: true });
    renderer.setSize(window.innerWidth, window.innerHeight);
    renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
    container.appendChild(renderer.domElement);

    // Vertex Shader
    const vertexShader = `
        varying vec2 vUv;
        void main() {
            vUv = uv;
            gl_Position = projectionMatrix * modelViewMatrix * vec4(position, 1.0);
        }
    `;

    // Fragment Shader: Custom noise generation for fluid silk effect
    const fragmentShader = `
        varying vec2 vUv;
        uniform float uTime;
        uniform vec3 uColor;
        uniform float uSpeed;
        uniform float uScale;
        uniform float uNoiseIntensity;
        const float e = 2.71828182845904523536;
        
        float noise(vec2 texCoord) {
            float G = e;
            vec2 r = (G * sin(G * texCoord));
            return fract(r.x * r.y * (1.0 + texCoord.x));
        }
        
        void main() {
            vec2 uv = vUv;
            vec2 tex = uv * uScale;
            float tOffset = uSpeed * uTime;
            
            tex.y += 0.03 * sin(8.0 * tex.x - tOffset);
            float pattern = 0.6 + 0.4 * sin(5.0 * (tex.x + tex.y + cos(3.0 * tex.x + 5.0 * tex.y) + 0.02 * tOffset) + sin(20.0 * (tex.x + tex.y - 0.1 * tOffset)));
            
            float rnd = noise(gl_FragCoord.xy);
            vec4 col = vec4(uColor, 1.0) * vec4(pattern) - rnd / 15.0 * uNoiseIntensity;
            col.a = 0.15; 
            gl_FragColor = col;
        }
    `;

    // Helper: Converts Hex color strings to Three.js Vector3 RGB
    function hexToRgb(hex) {
        const result = /^#?([a-f\d]{2})([a-f\d]{2})([a-f\d]{2})$/i.exec(hex);
        return result ? new THREE.Vector3(
            parseInt(result[1], 16) / 255,
            parseInt(result[2], 16) / 255,
            parseInt(result[3], 16) / 255
        ) : new THREE.Vector3(1, 1, 1);
    }

    // Mesh Setup
    const geometry = new THREE.PlaneGeometry(2, 2);
    const material = new THREE.ShaderMaterial({
        vertexShader: vertexShader,
        fragmentShader: fragmentShader,
        uniforms: {
            uTime: { value: 0 },
            uColor: { value: hexToRgb(config.color) },
            uSpeed: { value: config.speed },
            uScale: { value: config.scale },
            uNoiseIntensity: { value: config.noiseIntensity }
        },
        transparent: true
    });

    const mesh = new THREE.Mesh(geometry, material);
    scene.add(mesh);

    // Animation Loop
    const clock = new THREE.Clock();
    function animate() {
        requestAnimationFrame(animate);
        material.uniforms.uTime.value = clock.getElapsedTime();
        renderer.render(scene, camera);
    }
    animate();

    // Window Resize Handler
    window.addEventListener('resize', () => {
        renderer.setSize(window.innerWidth, window.innerHeight);
    });
}