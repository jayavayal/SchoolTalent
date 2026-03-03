window.schoolTalentConfetti = {
    burst: function () {
        const duration = 1200;
        const end = Date.now() + duration;
        const colors = ["#f3c46b", "#ffffff", "#7f58a5"];
        const canvas = document.createElement("canvas");
        canvas.style.position = "fixed";
        canvas.style.inset = "0";
        canvas.style.pointerEvents = "none";
        canvas.style.zIndex = "9999";
        document.body.appendChild(canvas);
        const ctx = canvas.getContext("2d");
        canvas.width = window.innerWidth;
        canvas.height = window.innerHeight;
        const particles = Array.from({ length: 120 }, () => ({
            x: Math.random() * canvas.width,
            y: -20 - Math.random() * 60,
            r: 2 + Math.random() * 4,
            vy: 2 + Math.random() * 5,
            vx: -2 + Math.random() * 4,
            c: colors[Math.floor(Math.random() * colors.length)]
        }));

        (function frame() {
            ctx.clearRect(0, 0, canvas.width, canvas.height);
            particles.forEach(p => {
                p.x += p.vx;
                p.y += p.vy;
                ctx.fillStyle = p.c;
                ctx.fillRect(p.x, p.y, p.r, p.r * 1.8);
            });
            if (Date.now() < end) {
                requestAnimationFrame(frame);
            } else {
                canvas.remove();
            }
        })();
    }
};

