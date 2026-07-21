import "../../Styles/App.css";
import { useEffect, useRef } from "react";
import * as THREE from "three";

const HologramPyramid = () => {
    const containerRef = useRef(null);
    useEffect(() => {
        const container = containerRef.current;
        if (!container) {
            return undefined;
        }

        const scene = new THREE.Scene();
        const camera = new THREE.PerspectiveCamera(40, container.clientWidth / container.clientHeight, 0.1, 100);
        camera.position.set(0, 0.5, 5.5);
        const renderer = new THREE.WebGLRenderer({ alpha: true, antialias: true });
        renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
        renderer.setSize(container.clientWidth, container.clientHeight);
        renderer.setClearColor(0x000000, 0);
        container.appendChild(renderer.domElement);
        const hologramGroup = new THREE.Group();
        scene.add(hologramGroup);

        /* Pyramid */
        const pyramidGeometry = new THREE.ConeGeometry(1.35, 2.25, 4, 1, false);
        pyramidGeometry.rotateY(Math.PI / 4);

        /* Soft transparent pyramid body */
        const pyramidBodyMaterial = new THREE.MeshBasicMaterial(
            {
                color: 0xF4A940,
                transparent: true,
                opacity: 0.07,
                side: THREE.DoubleSide,
                depthWrite: false,
                blending: THREE.AdditiveBlending
            });
        const pyramidBody = new THREE.Mesh(pyramidGeometry, pyramidBodyMaterial);
        hologramGroup.add(pyramidBody);

        /* Clean outer edges (EdgesGeometry prevents the unwanted X across the square base) */
        const pyramidEdgesGeometry = new THREE.EdgesGeometry(pyramidGeometry, 20);
        const pyramidEdgesMaterial = new THREE.LineBasicMaterial(
            {
                color: 0xF8B84A,
                transparent: true,
                opacity: 1,
                blending: THREE.AdditiveBlending
            });
        const pyramidEdges = new THREE.LineSegments(pyramidEdgesGeometry, pyramidEdgesMaterial);
        hologramGroup.add(pyramidEdges);

        /* Floating orange particles */
        const particleCount = 220;
        const particlePositions = new Float32Array(particleCount * 3);
        const particleSpeeds = new Float32Array(particleCount);
        for (let index = 0; index < particleCount; index += 1) {
            const offset = index * 3;
            const radius = 0.4 + Math.random() * 2.2;
            const angle = Math.random() * Math.PI * 2;
            particlePositions[offset] = Math.cos(angle) * radius;
            particlePositions[offset + 1] = -1.6 + Math.random() * 3.4;
            particlePositions[offset + 2] = Math.sin(angle) * radius;
            particleSpeeds[index] = 0.12 + Math.random() * 0.3;
        }

        const particleGeometry = new THREE.BufferGeometry();
        particleGeometry.setAttribute("position", new THREE.BufferAttribute(particlePositions, 3));
        const particleMaterial = new THREE.PointsMaterial(
            {
                color: 0xF4A940,
                size: 0.035,
                transparent: true,
                opacity: 0.8,
                depthWrite: false,
                blending: THREE.AdditiveBlending,
                sizeAttenuation: true
            });
        const particles = new THREE.Points(particleGeometry, particleMaterial);
        hologramGroup.add(particles);
        const clock = new THREE.Clock();
        let animationFrameId;

        /* Animate */
        const animate = () => {
            const elapsedTime = clock.getElapsedTime();
            /* Rotate the whole hologram slowly */
            hologramGroup.rotation.y = elapsedTime * 0.18;
            /* Float the pyramid gently */
            const floatingOffset = Math.sin(elapsedTime * 1.4) * 0.07;
            pyramidBody.position.y = floatingOffset;
            pyramidEdges.position.y = floatingOffset;
            /* Pulsing neon glow */
            const pulse = 0.75 + Math.sin(elapsedTime * 2.5) * 0.2;
            pyramidEdgesMaterial.opacity = 0.82 + pulse * 0.18;
            pyramidBodyMaterial.opacity = 0.04 + pulse * 0.04;
            /* Move particles upward */
            const positions = particleGeometry.attributes.position.array;
            for (let index = 0; index < particleCount; index += 1) {
                const yIndex = index * 3 + 1;
                positions[yIndex] += particleSpeeds[index] * 0.012;
                if (positions[yIndex] > 1.8) {
                    positions[yIndex] = -1.6;
                }
            }
            particleGeometry.attributes.position.needsUpdate = true;
            particles.rotation.y = -elapsedTime * 0.05;
            renderer.render(scene, camera);
            animationFrameId = window.requestAnimationFrame(animate);
        };
        animate();

        /* Resize */
        const handleResize = () => {
            const width = container.clientWidth;
            const height = container.clientHeight;
            if (width === 0 || height === 0) {
                return;
            }
            const isMobile = width <= 480;
            const isTablet = width <= 768;
            if (isMobile) {
                camera.position.set(0, 0.45, 6.6);
                hologramGroup.scale.setScalar(0.78);
                hologramGroup.position.y = 0.55;
            } else if (isTablet) {
                camera.position.set(0, 0.5, 6.1);
                hologramGroup.scale.setScalar(0.88);
                hologramGroup.position.y = 0.7;
            } else {
                camera.position.set(0, 0.5, 5.5);
                hologramGroup.scale.setScalar(1);
                hologramGroup.position.y = 0.9;
            }
            camera.aspect = width / height;
            camera.updateProjectionMatrix();
            renderer.setSize(width, height);
            renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
        };
        const resizeObserver = new ResizeObserver(handleResize);
        resizeObserver.observe(container);
        handleResize();

        return () => {
            window.cancelAnimationFrame(animationFrameId);
            resizeObserver.disconnect();

            pyramidGeometry.dispose();
            pyramidBodyMaterial.dispose();

            pyramidEdgesGeometry.dispose();
            pyramidEdgesMaterial.dispose();

            particleGeometry.dispose();
            particleMaterial.dispose();

            renderer.dispose();

            if (renderer.domElement.parentNode === container) {
                container.removeChild(renderer.domElement);
            }
        };
    }, []);

    return (
        <div ref={containerRef} className="hologram-pyramid" aria-hidden="true" />
    );
};

export default HologramPyramid;