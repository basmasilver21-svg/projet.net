// site.js - Scripts professionnels pour la gestion de produits
document.addEventListener('DOMContentLoaded', function () {
    // Initialiser toutes les fonctionnalités
    initProductFilters();
    initProductSearch();
    initProductCards();
    initStockAlerts();
    initQuickActions();
    initNotifications();
    updateProductStats();
});

// ========== NOTIFICATIONS ==========
function initNotifications() {
    // Créer le conteneur de notifications
    const notificationContainer = document.createElement('div');
    notificationContainer.id = 'notificationContainer';
    notificationContainer.style.position = 'fixed';
    notificationContainer.style.top = '20px';
    notificationContainer.style.right = '20px';
    notificationContainer.style.zIndex = '9999';
    document.body.appendChild(notificationContainer);
}

function showNotification(message, type = 'info', title = null) {
    const container = document.getElementById('notificationContainer');
    if (!container) return;

    const types = {
        success: { icon: 'bi-check-circle-fill', color: '#2ecc71', title: 'Succès' },
        error: { icon: 'bi-exclamation-circle-fill', color: '#e74c3c', title: 'Erreur' },
        warning: { icon: 'bi-exclamation-triangle-fill', color: '#f39c12', title: 'Avertissement' },
        info: { icon: 'bi-info-circle-fill', color: '#3498db', title: 'Information' }
    };

    const notificationType = types[type] || types.info;

    const notificationId = 'notification-' + Date.now();
    const notification = document.createElement('div');
    notification.id = notificationId;
    notification.className = `notification ${type}`;
    notification.innerHTML = `
        <i class="bi ${notificationType.icon} notification-icon" style="color: ${notificationType.color}"></i>
        <div class="notification-content">
            <div class="notification-title">${title || notificationType.title}</div>
            <div class="notification-message">${message}</div>
        </div>
        <button type="button" class="btn-close" onclick="closeNotification('${notificationId}')"></button>
    `;

    container.appendChild(notification);

    // Afficher avec animation
    setTimeout(() => {
        notification.classList.add('show');
    }, 10);

    // Supprimer automatiquement après 5 secondes
    setTimeout(() => {
        closeNotification(notificationId);
    }, 5000);
}

function closeNotification(notificationId) {
    const notification = document.getElementById(notificationId);
    if (notification) {
        notification.classList.remove('show');
        setTimeout(() => {
            notification.remove();
        }, 300);
    }
}

// ========== FILTRES DES PRODUITS ==========
function initProductFilters() {
    const filterForm = document.querySelector('#filterForm');
    if (!filterForm) return;

    const filterSelects = filterForm.querySelectorAll('select[name="categorie"], select[name="fournisseur"]');

    filterSelects.forEach(select => {
        select.addEventListener('change', function () {
            // Ajouter une animation de chargement
            const submitBtn = filterForm.querySelector('button[type="submit"]');
            if (submitBtn) {
                const originalText = submitBtn.innerHTML;
                submitBtn.innerHTML = '<span class="loading-spinner"></span>';
                submitBtn.disabled = true;

                setTimeout(() => {
                    filterForm.submit();
                }, 300);
            } else {
                filterForm.submit();
            }
        });
    });

    // Réinitialiser les filtres
    const resetButton = document.querySelector('#resetFilters');
    if (resetButton) {
        resetButton.addEventListener('click', function (e) {
            e.preventDefault();

            // Ajouter une animation
            this.innerHTML = '<span class="loading-spinner"></span>';
            this.disabled = true;

            filterForm.reset();

            setTimeout(() => {
                filterForm.submit();
            }, 300);
        });
    }
}

// ========== RECHERCHE EN TEMPS RÉEL ==========
function initProductSearch() {
    const searchInput = document.querySelector('#searchInput');
    if (!searchInput) return;

    let searchTimeout;
    const searchIcon = searchInput.previousElementSibling;

    searchInput.addEventListener('input', function () {
        clearTimeout(searchTimeout);

        // Ajouter une animation sur l'icône
        if (searchIcon && searchIcon.classList.contains('bi-search')) {
            searchIcon.classList.remove('bi-search');
            searchIcon.classList.add('bi-hourglass-split');
        }

        searchTimeout = setTimeout(function () {
            const searchTerm = searchInput.value.trim();

            if (searchTerm.length >= 2 || searchTerm.length === 0) {
                // Réinitialiser l'icône
                if (searchIcon && searchIcon.classList.contains('bi-hourglass-split')) {
                    searchIcon.classList.remove('bi-hourglass-split');
                    searchIcon.classList.add('bi-search');
                }

                const form = searchInput.closest('form');
                if (form) {
                    form.submit();
                }
            }
        }, 500);
    });

    // Clear search
    const clearSearchBtn = document.querySelector('#clearSearch');
    if (clearSearchBtn) {
        clearSearchBtn.addEventListener('click', function () {
            searchInput.value = '';
            searchInput.closest('form').submit();
        });
    }
}

// ========== GESTION DES CARTES PRODUITS ==========
function initProductCards() {
    const productCards = document.querySelectorAll('.product-card');

    productCards.forEach(function (card, index) {
        // Animation d'entrée
        card.style.animationDelay = `${index * 0.05}s`;

        // Quick view modal
        const quickViewBtn = card.querySelector('.quick-view-btn');
        if (quickViewBtn) {
            quickViewBtn.addEventListener('click', function (e) {
                e.preventDefault();
                e.stopPropagation();
                const productId = this.dataset.productId;
                showQuickView(productId);
            });
        }

        // Effet de click sur toute la carte
        card.addEventListener('click', function (e) {
            if (!e.target.closest('.quick-view-btn') &&
                !e.target.closest('.add-to-cart-btn') &&
                !e.target.closest('.quick-edit-btn')) {
                const productLink = card.querySelector('.product-card-link');
                if (productLink) {
                    window.location.href = productLink.href;
                }
            }
        });
    });

    // Gestion du tri
    const sortSelect = document.querySelector('#sortProducts');
    if (sortSelect) {
        sortSelect.addEventListener('change', function () {
            const sortValue = this.value;
            showNotification(`Tri appliqué: ${this.options[this.selectedIndex].text}`, 'info');
            sortProductCards(sortValue);
        });
    }
}

function sortProductCards(sortBy) {
    const container = document.querySelector('#productsGrid');
    if (!container) return;

    const cards = Array.from(container.querySelectorAll('.product-card'));
    if (cards.length === 0) return;

    // Ajouter un overlay de chargement
    const loadingOverlay = document.createElement('div');
    loadingOverlay.className = 'loading-overlay';
    loadingOverlay.innerHTML = '<div class="loading-spinner"></div>';
    container.parentNode.appendChild(loadingOverlay);

    // Trier après un délai pour l'animation
    setTimeout(() => {
        cards.sort(function (a, b) {
            const getValue = (card, type) => {
                switch (type) {
                    case 'price':
                        return parseFloat(card.dataset.price || 0);
                    case 'name':
                        return (card.dataset.name || '').toLowerCase();
                    case 'date':
                        return new Date(card.dataset.date || 0);
                    case 'stock':
                        return parseInt(card.dataset.stock || 0);
                    default:
                        return 0;
                }
            };

            const aValue = getValue(a, sortBy.split('_')[0]);
            const bValue = getValue(b, sortBy.split('_')[0]);
            const order = sortBy.split('_')[1];

            if (typeof aValue === 'string') {
                return order === 'asc' ? aValue.localeCompare(bValue) : bValue.localeCompare(aValue);
            } else {
                return order === 'asc' ? aValue - bValue : bValue - aValue;
            }
        });

        // Réorganiser les cartes avec animation
        container.innerHTML = '';
        cards.forEach((card, index) => {
            card.style.animationDelay = `${index * 0.05}s`;
            card.classList.add('fade-in');
            container.appendChild(card);
        });

        // Retirer l'overlay
        loadingOverlay.remove();
    }, 300);
}

// ========== ALERTES DE STOCK ==========
function initStockAlerts() {
    const lowStockItems = document.querySelectorAll('.badge.bg-warning, .badge.bg-danger');
    const outOfStockItems = document.querySelectorAll('.badge.bg-secondary, .badge.bg-danger');

    // Compter les alertes
    let lowStockCount = 0;
    let outOfStockCount = 0;

    lowStockItems.forEach(item => {
        if (item.textContent.includes('faible') || item.classList.contains('bg-warning')) {
            lowStockCount++;
        }
    });

    outOfStockItems.forEach(item => {
        if (item.textContent.includes('rupture') || item.classList.contains('bg-secondary')) {
            outOfStockCount++;

            // Mettre en évidence les produits en rupture
            const card = item.closest('.product-card');
            if (card) {
                card.classList.add('out-of-stock');

                // Ajouter un badge de rupture
                const outOfStockBadge = document.createElement('div');
                outOfStockBadge.className = 'stock-badge out-of-stock';
                outOfStockBadge.innerHTML = '<i class="bi bi-x-circle"></i> Rupture de stock';
                card.querySelector('.product-card-content')?.appendChild(outOfStockBadge);
            }
        }
    });

    // Afficher une notification globale si nécessaire
    if ((lowStockCount > 0 || outOfStockCount > 0) && !sessionStorage.getItem('stockAlertShown')) {
        setTimeout(() => {
            let message = '';
            if (outOfStockCount > 0 && lowStockCount > 0) {
                message = `${outOfStockCount} produit(s) en rupture et ${lowStockCount} produit(s) avec stock faible`;
            } else if (outOfStockCount > 0) {
                message = `${outOfStockCount} produit(s) en rupture de stock`;
            } else {
                message = `${lowStockCount} produit(s) avec stock faible`;
            }

            showNotification(message, 'warning', 'Alerte Stock');
            sessionStorage.setItem('stockAlertShown', 'true');
        }, 3000);
    }
}

// ========== ACTIONS RAPIDES ==========
function initQuickActions() {
    // Ajout au panier
    document.querySelectorAll('.add-to-cart-btn').forEach(function (button) {
        button.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();

            const productId = this.dataset.productId;
            const productName = this.dataset.productName || 'Produit';

            // Animation sur le bouton
            const originalHTML = this.innerHTML;
            this.innerHTML = '<span class="loading-spinner"></span>';
            this.disabled = true;

            // Simuler l'appel API
            setTimeout(() => {
                addToCart(productId, productName);
                this.innerHTML = originalHTML;
                this.disabled = false;
            }, 800);
        });
    });

    // Édition rapide
    document.querySelectorAll('.quick-edit-btn').forEach(function (button) {
        button.addEventListener('click', function (e) {
            e.preventDefault();
            e.stopPropagation();

            const productId = this.dataset.productId;
            openQuickEdit(productId);
        });
    });
}

// ========== VUE RAPIDE DES PRODUITS ==========
function showQuickView(productId) {
    // Afficher un overlay de chargement
    const loadingModal = document.createElement('div');
    loadingModal.className = 'modal fade show d-block';
    loadingModal.style.backgroundColor = 'rgba(0,0,0,0.5)';
    loadingModal.innerHTML = `
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-body text-center py-5">
                    <div class="loading-spinner mb-3"></div>
                    <p>Chargement des détails du produit...</p>
                </div>
            </div>
        </div>
    `;
    document.body.appendChild(loadingModal);

    // Simuler l'appel API (remplacez par votre véritable appel)
    setTimeout(() => {
        loadingModal.remove();

        // Données de démonstration
        const productData = {
            nom: 'Produit Démo',
            prix: '49.99',
            description: 'Ceci est un produit de démonstration pour afficher les détails.',
            quantite: 15,
            categorie: 'Électronique',
            fournisseurNom: 'Fournisseur ABC',
            imageUrl: 'https://via.placeholder.com/400x300'
        };

        // Créer et afficher la modal
        const modalHtml = `
            <div class="modal fade" id="quickViewModal" tabindex="-1" aria-hidden="true">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header bg-primary text-white">
                            <h5 class="modal-title">${productData.nom}</h5>
                            <button type="button" class="btn-close btn-close-white" data-bs-dismiss="modal"></button>
                        </div>
                        <div class="modal-body">
                            <div class="row">
                                <div class="col-md-6">
                                    <img src="${productData.imageUrl}" 
                                         class="img-fluid rounded shadow" 
                                         alt="${productData.nom}"
                                         style="max-height: 300px; object-fit: cover;">
                                </div>
                                <div class="col-md-6">
                                    <h4 class="text-primary fw-bold mb-3">${productData.prix} €</h4>
                                    <div class="mb-3">
                                        <span class="badge bg-success">En stock</span>
                                        <span class="ms-2 text-muted">${productData.quantite} unités disponibles</span>
                                    </div>
                                    <p class="mb-3">${productData.description}</p>
                                    <div class="product-details">
                                        <p class="mb-2">
                                            <i class="bi bi-tag me-2"></i>
                                            <strong>Catégorie:</strong> ${productData.categorie}
                                        </p>
                                        <p class="mb-2">
                                            <i class="bi bi-truck me-2"></i>
                                            <strong>Fournisseur:</strong> ${productData.fournisseurNom}
                                        </p>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                                <i class="bi bi-x-circle me-2"></i>Fermer
                            </button>
                            <a href="/Products/Details/${productId}" class="btn btn-primary">
                                <i class="bi bi-eye me-2"></i>Voir les détails complets
                            </a>
                        </div>
                    </div>
                </div>
            </div>
        `;

        document.body.insertAdjacentHTML('beforeend', modalHtml);

        const modalElement = document.getElementById('quickViewModal');
        const modal = new bootstrap.Modal(modalElement);
        modal.show();

        // Nettoyage après fermeture
        modalElement.addEventListener('hidden.bs.modal', function () {
            this.remove();
        });

    }, 1000);
}

// ========== AJOUT AU PANIER ==========
function addToCart(productId, productName) {
    // Simuler l'ajout au panier
    showNotification(`${productName} ajouté au panier`, 'success');

    // Mettre à jour le compteur du panier
    const cartCount = document.querySelector('#cartCount');
    if (cartCount) {
        let count = parseInt(cartCount.textContent) || 0;
        count++;
        cartCount.textContent = count;
        cartCount.style.display = 'flex';

        // Animation
        cartCount.classList.add('pulse-animation');
        setTimeout(() => {
            cartCount.classList.remove('pulse-animation');
        }, 1000);
    }

    // Mettre à jour via API (simulation)
    fetch('/Panier/Add', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
        },
        body: JSON.stringify({ productId: productId, quantity: 1 })
    }).catch(error => {
        console.error('Erreur:', error);
    });
}

function openQuickEdit(productId) {
    // Rediriger vers la page d'édition
    window.location.href = `/Products/Edit/${productId}`;
}

// ========== STATISTIQUES ==========
function updateProductStats() {
    const statsContainer = document.querySelector('#productStats');
    if (!statsContainer) return;

    // Simuler l'appel API
    setTimeout(() => {
        const statsData = {
            totalProducts: 45,
            inStockProducts: 32,
            lowStockProducts: 8,
            outOfStockProducts: 5
        };

        statsContainer.innerHTML = `
            <div class="stats-grid">
                <div class="stat-card">
                    <i class="bi bi-box display-4 text-primary"></i>
                    <div class="stat-value" data-target="${statsData.totalProducts}">0</div>
                    <div class="stat-label">Produits totaux</div>
                </div>
                <div class="stat-card">
                    <i class="bi bi-check-circle display-4 text-success"></i>
                    <div class="stat-value" data-target="${statsData.inStockProducts}">0</div>
                    <div class="stat-label">En stock</div>
                </div>
                <div class="stat-card">
                    <i class="bi bi-exclamation-triangle display-4 text-warning"></i>
                    <div class="stat-value" data-target="${statsData.lowStockProducts}">0</div>
                    <div class="stat-label">Stock faible</div>
                </div>
                <div class="stat-card">
                    <i class="bi bi-x-circle display-4 text-danger"></i>
                    <div class="stat-value" data-target="${statsData.outOfStockProducts}">0</div>
                    <div class="stat-label">Rupture</div>
                </div>
            </div>
        `;

        // Initialiser les compteurs animés
        initCounters();
    }, 500);
}

function initCounters() {
    const counters = document.querySelectorAll('.stat-value');

    counters.forEach(counter => {
        const target = parseInt(counter.getAttribute('data-target'));
        const duration = 2000; // 2 secondes
        const step = Math.ceil(target / (duration / 16)); // 60fps
        let current = 0;

        const updateCounter = () => {
            current += step;
            if (current > target) {
                current = target;
            }

            counter.textContent = current;

            if (current < target) {
                requestAnimationFrame(updateCounter);
            }
        };

        updateCounter();
    });
}

// Actualiser les stats toutes les 30 secondes
setInterval(updateProductStats, 30000);