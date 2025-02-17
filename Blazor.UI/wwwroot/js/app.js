


document.addEventListener('DOMContentLoaded',
    function() {
        // Get the reference to the div element
        var reconnectModal = document.getElementById('components-reconnect-modal');


        // Check if the element exists before setting up the observer
        if (reconnectModal) {

            // set style to display none (init)
            reconnectModal.style.display = 'none';

            var observer = new MutationObserver(function(mutations) {
                mutations.forEach(function(mutation) {
                    // Check if the 'display' style property has changed to 'block'
                    if (mutation.attributeName === 'style' && reconnectModal.style.display === 'block') {
                        reloadPage();
                    }
                });
            });

            function reloadPage() {
                console.log("RELOAD PAGE");

                // Disconnect the observer when it's no longer needed
                if (observer !== undefined) {
                    observer.disconnect();
                }

                document.location.reload();
            }

            // Configure and start the MutationObserver
            const observerConfig = { attributes: true, attributeFilter: ['style'] };
            observer.observe(reconnectModal, observerConfig);
        }
    });