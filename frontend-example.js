/**
 * Frontend example for using the NextUp Merger plugin API
 * This code can be injected into Jellyfin's web interface or used in a browser extension
 */

class NextUpMerger {
    constructor() {
        this.apiBase = '/NextUpMerger';
        this.userId = this.getCurrentUserId();
    }

    /**
     * Get the current user ID from Jellyfin
     */
    getCurrentUserId() {
        // This is a simplified example - you'd need to get the actual user ID
        // from Jellyfin's internal state or API
        const userInfo = window.ApiClient?.getCurrentUser?.();
        return userInfo?.Id || null;
    }

    /**
     * Fetch merged continue watching items from the plugin API
     */
    async getMergedContinueWatching(limit = 50) {
        try {
            const response = await fetch(`${this.apiBase}/ContinueWatching?userId=${this.userId}&limit=${limit}`);
            
            if (!response.ok) {
                throw new Error(`HTTP error! status: ${response.status}`);
            }
            
            const items = await response.json();
            console.log('Merged continue watching items:', items);
            return items;
        } catch (error) {
            console.error('Error fetching merged continue watching:', error);
            return [];
        }
    }

    /**
     * Hide original Next Up and Continue Watching sections
     */
    hideOriginalSections() {
        // Hide Next Up section
        const nextUpSection = document.querySelector('[data-section="nextup"]');
        if (nextUpSection) {
            nextUpSection.style.display = 'none';
        }

        // Hide Continue Watching section
        const continueWatchingSection = document.querySelector('[data-section="continuewatching"]');
        if (continueWatchingSection) {
            continueWatchingSection.style.display = 'none';
        }
    }

    /**
     * Create a new merged section
     */
    createMergedSection(items) {
        // Find the home screen container
        const homeContainer = document.querySelector('.homePage');
        if (!homeContainer) {
            console.error('Could not find home page container');
            return;
        }

        // Create the merged section
        const mergedSection = document.createElement('div');
        mergedSection.className = 'section';
        mergedSection.setAttribute('data-section', 'merged-continue-watching');
        
        mergedSection.innerHTML = `
            <div class="sectionTitleContainer">
                <h2 class="sectionTitle">Continue Watching</h2>
            </div>
            <div class="itemsContainer">
                <div class="itemsContainerContent">
                    ${this.renderItems(items)}
                </div>
            </div>
        `;

        // Insert the merged section at the top
        homeContainer.insertBefore(mergedSection, homeContainer.firstChild);
    }

    /**
     * Render items in the merged section
     */
    renderItems(items) {
        return items.map(item => `
            <div class="itemContainer" data-item-id="${item.Id}">
                <div class="itemImageContainer">
                    <img src="${item.PrimaryImageTag ? `/Items/${item.Id}/Images/Primary?tag=${item.PrimaryImageTag}` : '/images/placeholder.png'}" 
                         alt="${item.Name}" 
                         class="itemImage" />
                </div>
                <div class="itemDetails">
                    <h3 class="itemName">${item.Name}</h3>
                    <p class="itemDescription">${item.Overview || ''}</p>
                </div>
            </div>
        `).join('');
    }

    /**
     * Initialize the merger
     */
    async init() {
        if (!this.userId) {
            console.error('Could not get user ID');
            return;
        }

        try {
            // Get merged items
            const mergedItems = await this.getMergedContinueWatching();
            
            if (mergedItems.length > 0) {
                // Hide original sections
                this.hideOriginalSections();
                
                // Create merged section
                this.createMergedSection(mergedItems);
                
                console.log('NextUp Merger initialized successfully');
            } else {
                console.log('No merged items found');
            }
        } catch (error) {
            console.error('Failed to initialize NextUp Merger:', error);
        }
    }
}

// Initialize when the page loads
document.addEventListener('DOMContentLoaded', () => {
    const merger = new NextUpMerger();
    merger.init();
});

// Also initialize when navigating to home page
window.addEventListener('hashchange', () => {
    if (window.location.hash === '#/home' || window.location.hash === '') {
        setTimeout(() => {
            const merger = new NextUpMerger();
            merger.init();
        }, 1000); // Wait for page to load
    }
});
