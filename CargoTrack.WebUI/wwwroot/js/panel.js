
(() => {
    const modalElement = document.getElementById('confirmModal');
    if (!modalElement) return;

    const modal = new bootstrap.Modal(modalElement);
    const title = modalElement.querySelector('[data-confirm-title]');
    const detail = modalElement.querySelector('[data-confirm-text]');
    const okButton = modalElement.querySelector('[data-confirm-ok]');
    let pendingForm = null;

    document.addEventListener('submit', event => {
        const form = event.target;
        if (!form.matches('form[data-confirm]') || form.dataset.confirmed === 'true') return;

        event.preventDefault();
        pendingForm = form;
        title.textContent = form.dataset.confirm;
        detail.textContent = form.dataset.confirmDetail || 'Bu işlem geri alınamaz.';
        okButton.textContent = form.dataset.confirmButton || 'Evet, sil';
        modal.show();
    });

    okButton.addEventListener('click', () => {
        if (!pendingForm) return;
        pendingForm.dataset.confirmed = 'true';
        okButton.disabled = true; // çift tıklamada iki kez gönderilmesin
        pendingForm.submit();
    });

    modalElement.addEventListener('hidden.bs.modal', () => {
        okButton.disabled = false;
        pendingForm = null;
    });
})();


(() => {
    const canvases = document.querySelectorAll('canvas[data-chart]');
    if (canvases.length === 0) return;

    const script = document.createElement('script');
    script.src = 'https://cdn.jsdelivr.net/npm/chart.js@4.4.1/dist/chart.umd.min.js';
    script.onload = () => {
        Chart.defaults.font.family = "'Hanken Grotesk', system-ui, sans-serif";
        Chart.defaults.color = '#43474e';

        canvases.forEach(canvas => {
            const config = JSON.parse(canvas.dataset.chart);
            const isDoughnut = config.type === 'doughnut';

            new Chart(canvas, {
                type: config.type,
                data: {
                    labels: config.labels,
                    datasets: [{
                        data: config.data,
                        backgroundColor: config.colors,
                        borderRadius: isDoughnut ? 0 : 6,
                        borderWidth: isDoughnut ? 2 : 0,
                        borderColor: '#ffffff',
                        maxBarThickness: 48
                    }]
                },
                options: {
                    maintainAspectRatio: false,
                    cutout: isDoughnut ? '68%' : undefined,
                    plugins: {
                        legend: isDoughnut
                            ? { position: 'bottom', labels: { boxWidth: 10, boxHeight: 10, usePointStyle: true, padding: 14 } }
                            : { display: false }
                    },
                    scales: isDoughnut ? {} : {
                        y: { beginAtZero: true, ticks: { precision: 0 }, grid: { color: '#eff4ff' } },
                        x: { grid: { display: false } }
                    }
                }
            });
        });
    };
    document.head.appendChild(script);
})();