// Define a global function to create a gauge chart using Chart.js
window.createGauge = (id, value, thresholds) => {
    // Get the 2D drawing context of the canvas element by ID
    const ctx = document.getElementById(id).getContext('2d');

    // Set default gauge color and status text
    let gaugeColor = '#4caf50'; // Default to green (Optimal)
    let statusText = '';

    // Determine the gauge color and status text based on the input value
    if (value === 0) {
        // If value is zero, treat as not available
        gaugeColor = '#f44336'; // Red
        statusText = 'N/A';
    } else {
        // Map value to appropriate status based on thresholds
        if (value < thresholds.WarningLow) {
            gaugeColor = '#f44336'; // Red
            statusText = 'Warning Low';
        } else if (value < thresholds.OptimalLow) {
            gaugeColor = '#ffeb3b'; // Yellow
            statusText = 'Optimal Low';
        } else if (value <= thresholds.OptimalHigh) {
            gaugeColor = '#4caf50'; // Green
            statusText = 'Optimal';
        } else if (value <= thresholds.WarningHigh) {
            gaugeColor = '#ffeb3b'; // Yellow
            statusText = 'Optimal High';
        } else if (value > thresholds.WarningHigh) {
            gaugeColor = '#f44336'; // Red
            statusText = 'Warning High';
        }
    }

    // Create the Chart.js doughnut chart
    new Chart(ctx, {
        type: 'doughnut',
        data: {
            datasets: [{
                data: [100], // 100% filled arc, static
                backgroundColor: [gaugeColor], // Dynamic color based on value
                borderWidth: 0, // No border
                circumference: 180, // Half-circle gauge
                rotation: 270, // Start from bottom center
                cutout: '75%' // Inner radius (makes it donut shaped)
            }]
        },
        options: {
            plugins: {
                legend: { display: false }, // Hide the legend

                // Tooltip configuration
                tooltip: {
                    enabled: !!statusText, // Enable only if status text exists
                    callbacks: {
                        // Tooltip label format
                        label: () => value === 0
                            ? `${statusText}: N/A`
                            : `${statusText}: ${value.toFixed(1)}\u00B0C`
                    }
                },

                // Custom plugin: center text in the gauge
                centerText: {
                    text: value === 0 ? 'N/A' : `${value.toFixed(1)}\u00B0C`, // Main value text
                    color: gaugeColor // Color matches gauge segment
                }
            }
        },

        // Plugin for drawing center text
        plugins: [{
            id: 'centerText',
            beforeDraw(chart) {
                const { width } = chart;
                const { ctx } = chart;
                const text = chart.config.options.plugins.centerText.text;
                const textColor = chart.config.options.plugins.centerText.color;

                ctx.save(); // Save current drawing state
                ctx.font = '40px Arial'; // Font style
                ctx.fillStyle = '#000'; // You can use `textColor` here if needed
                ctx.textAlign = 'center'; // Horizontal center
                ctx.textBaseline = 'middle'; // Vertical center
                ctx.fillText(text, width / 2, chart._metasets[0].data[0].y - 30); // Draw text above the arc
                ctx.restore(); // Restore previous state
            }
        }]
    });
};
