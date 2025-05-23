window.createGauge = (id, value, thresholds) => {
    const ctx = document.getElementById(id).getContext('2d');

    let gaugeColor = '#4caf50'; // Default green
    let statusText = '';

    if (value === 0) {
        gaugeColor = '#D3D3D3';
        statusText = 'N/A';
    } else {
        if (value < thresholds.WarningLow) {
            gaugeColor = '#f44336';
            statusText = 'Warning Low';
        } else if (value < thresholds.OptimalLow) {
            gaugeColor = '#ffeb3b';
            statusText = 'Over Low';
        } else if (value <= thresholds.OptimalHigh) {
            gaugeColor = '#4caf50';
            statusText = 'Optimal';
        } else if (value <= thresholds.WarningHigh) {
            gaugeColor = '#ffeb3b';
            statusText = 'Over High';
        } else if (value > thresholds.WarningHigh) {
            gaugeColor = '#f44336';
            statusText = 'Warning High';
        }
    }

    new Chart(ctx, {
        type: 'doughnut',
        data: {
            datasets: [{
                data: [100],
                backgroundColor: [gaugeColor],
                borderWidth: 0,
                circumference: 180,
                rotation: 270,
                cutout: '75%'
            }]
        },
        options: {
            plugins: {
                legend: { display: false },
                tooltip: {
                    enabled: !!statusText,
                    callbacks: {
                        label: () => value === 0 ? `${statusText}: N/A` : `${statusText}: ${value.toFixed(1)}\u00B0C`
                    }
                },
                centerText: {
                    text: value === 0 ? 'N/A' : `${value.toFixed(1)}\u00B0C`,
                    color: gaugeColor
                }
            }
        },
        plugins: [{
            id: 'centerText',
            beforeDraw(chart) {
                const { width } = chart;
                const { ctx } = chart;
                const text = chart.config.options.plugins.centerText.text;
                const textColor = chart.config.options.plugins.centerText.color;

                ctx.save();
                ctx.font = '40px Arial';
                ctx.fillStyle = '#000'; //textColor || '#333';
                ctx.textAlign = 'center';
                ctx.textBaseline = 'middle';
                ctx.fillText(text, width / 2, chart._metasets[0].data[0].y - 30);
                ctx.restore();
            }
        }]
    });
};
