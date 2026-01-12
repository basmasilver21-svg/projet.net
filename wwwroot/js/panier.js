// Fonctions pour la gestion du panier via AJAX
class PanierManager {
    constructor() {
        this.updatePanierCount();
    }

    async updatePanierCount() {
        try {
            const response = await fetch('/api/PanierApi/count');
            if (response.ok) {
                const data = await response.json();
                this.updatePanierBadge(data.count);
            }
        } catch (error) {
            console.error('Erreur lors de la mise à jour du compteur panier:', error);
        }
    }

    updatePanierBadge(count) {
        const badge = document.querySelector('.panier-count');
        if (badge) {
            badge.textContent = count;
            badge.style.display = count > 0 ? 'inline' : 'none';
        }
    }

    async ajouterAuPanier(productId, quantite = 1) {
        try {
            const response = await fetch('/api/PanierApi/add', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify({
                    productId: productId,
                    quantite: quantite
                })
            });

            const data = await response.json();

            if (response.ok) {
                this.updatePanierBadge(data.count);
                this.showNotification(data.message, 'success');
            } else {
                this.showNotification(data.message, 'error');
            }
        } catch (error) {
            console.error('Erreur lors de l\'ajout au panier:', error);
            this.showNotification('Erreur lors de l\'ajout au panier', 'error');
        }
    }

    showNotification(message, type) {
        // Créer une notification toast
        const toast = document.createElement('div');
        toast.className = `alert alert-${type === 'success' ? 'success' : 'danger'} alert-dismissible fade show position-fixed`;
        toast.style.cssText = 'top: 20px; right: 20px; z-index: 9999; min-width: 300px;';
        toast.innerHTML = `
            <i class="fas fa-${type === 'success' ? 'check-circle' : 'exclamation-circle'}"></i> ${message}
            <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
        `;

        document.body.appendChild(toast);

        // Supprimer automatiquement après 5 secondes
        setTimeout(() => {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
        }, 5000);
    }
}

// Initialiser le gestionnaire de panier
document.addEventListener('DOMContentLoaded', function() {
    if (typeof User !== 'undefined' && User.Identity && User.Identity.IsAuthenticated) {
        window.panierManager = new PanierManager();

        // Ajouter des gestionnaires d'événements pour les boutons d'ajout au panier
        document.querySelectorAll('.btn-ajouter-panier').forEach(button => {
            button.addEventListener('click', function(e) {
                e.preventDefault();
                const productId = this.dataset.productId;
                const quantite = this.dataset.quantite || 1;
                window.panierManager.ajouterAuPanier(parseInt(productId), parseInt(quantite));
            });
        });
    }
});