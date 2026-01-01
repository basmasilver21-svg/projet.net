// products.js - Gestion des produits simplifiée

document.addEventListener('DOMContentLoaded', function () {
    console.log('Gestion des produits initialisée');

    // Initialiser les fonctionnalités
    initProductInteractions();
    initCartCounter();
    initResponsiveLayout();
});

// Interactions produits
function initProductInteractions() {
    // Cartes produits
    const productCards = document.querySelectorAll('.product-card');

    productCards.forEach(card => {
        // Effet hover
        card.addEventListener('mouseenter', () => {
            card.style.transform = 'translateY(-10px)';
            card.style.boxShadow = '0 20px 40px rgba(0, 0, 0, 0.4)';
        });

        card.addEventListener('mouseleave', () => {
            card.style.transform = '';
            card.style.boxShadow = '';
        });

        // Quick view
        const quickViewBtn = card.querySelector('.quick-view');
        if (quickViewBtn) {
            quickViewBtn.addEventListener('click', (e) => {
                e.preventDefault();
                const productId = card.dataset.productId;
                showQuickView(productId);
            });
        }
    });
}

// Gestion du compteur panier
function initCartCounter() {
    const addToCartBtns = document.querySelectorAll('.add-to-cart');

    addToCartBtns.forEach(btn => {
        btn.addEventListener('click', async function (e) {
            e.preventDefault();

            const productId = this.dataset.productId;
            const productName = this.dataset.productName;

            try {
                // Simuler l'ajout au panier
                await simulateAddToCart(productId);

                // Notification
                showToast(`${productName} ajouté au panier`, 'success');

                // Mettre à jour le compteur
                window.triggerCartUpdate();

            } catch (error) {
                console.error('Erreur:', error);
                showToast('Erreur lors de l\'ajout au panier', 'error');
            }
        });
    });
}

// Layout responsive
function initResponsiveLayout() {
    function handleResize() {
        const container = document.querySelector('#productsGrid');
        if (!container) return;

        const width = window.innerWidth;
        let cols = 4;

        if (width < 576) cols = 1;
        else if (width < 768) cols = 2;
        else if (width < 992) cols = 3;

        container.className = `row row-cols-${cols} g-4`;
    }

    window.addEventListener('resize', handleResize);
    handleResize();
}

// Fonctions utilitaires
async function simulateAddToCart(productId) {
    // Simuler une requête API
    return new Promise(resolve => {
        setTimeout(() => resolve({ success: true }), 500);
    });
}

function showToast(message, type = 'info') {
    const toast = document.createElement('div');
    toast.className = `toast align-items-center text-white bg-${type} border-0`;
    toast.setAttribute('role', 'alert');
    toast.innerHTML = `
        <div class="d-flex">
            <div class="toast-body">
                <i class="bi ${type === 'success' ? 'bi-check-circle' : 'bi-exclamation-triangle'} me-2"></i>
                ${message}
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
        </div>
    `;

    document.body.appendChild(toast);
    const bsToast = new bootstrap.Toast(toast);
    bsToast.show();

    setTimeout(() => {
        toast.remove();
    }, 3000);
}

// API pour les produits
window.ProductAPI = {
    async searchProducts(query) {
        // Simulation de recherche
        return new Promise(resolve => {
            setTimeout(() => {
                resolve({ results: [] });
            }, 300);
        });
    },

    async getProductStats() {
        return new Promise(resolve => {
            setTimeout(() => {
                resolve({
                    total: 0,
                    inStock: 0,
                    lowStock: 0,
                    outOfStock: 0
                });
            }, 200);
        });
    }
};

// Initialisation automatique
console.log('ProductManager prêt');