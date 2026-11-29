(function () {
    const sidebarMenu = document.getElementById('sidebarMenu');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const mainContent = document.getElementById('mainContent');
    const footerContent = document.getElementById('footerContent');
    const storageKey = 'inventa-sidebar-collapsed';

    if (sidebarMenu && sidebarToggle && mainContent && footerContent) {
        function collapseSidebar() {
            sidebarMenu.classList.add('collapsed');
            mainContent.classList.add('sidebar-collapsed');
            footerContent.classList.add('sidebar-collapsed');
            sidebarToggle.innerHTML = '<i class="bi bi-layout-sidebar"></i>';
            localStorage.setItem(storageKey, 'true');
        }

        function expandSidebar() {
            sidebarMenu.classList.remove('collapsed');
            mainContent.classList.remove('sidebar-collapsed');
            footerContent.classList.remove('sidebar-collapsed');
            sidebarToggle.innerHTML = '<i class="bi bi-chevron-left"></i>';
            localStorage.setItem(storageKey, 'false');
        }

        function initializeSidebar() {
            const isCollapsed = localStorage.getItem(storageKey) === 'true';
            if (isCollapsed || window.innerWidth <= 768) {
                collapseSidebar();
            } else {
                expandSidebar();
            }
        }

        sidebarToggle.addEventListener('click', function (event) {
            event.preventDefault();

            if (sidebarMenu.classList.contains('collapsed')) {
                expandSidebar();
                if (window.innerWidth <= 768) {
                    sidebarMenu.classList.add('mobile-open');
                }
            } else {
                collapseSidebar();
                sidebarMenu.classList.remove('mobile-open');
            }
        });

        window.addEventListener('resize', function () {
            if (window.innerWidth > 768) {
                sidebarMenu.classList.remove('mobile-open');
            }
        });

        initializeSidebar();
    }

    // Global SweetAlert2 delete confirmation helper
    window.confirmDeleteUrl = function (url, itemName) {
        Swal.fire({
            title: 'Confirm Deletion',
            text: `Are you sure you want to delete "${itemName}"? This action cannot be undone.`,
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#e11d48',
            cancelButtonColor: '#64748b',
            confirmButtonText: 'Yes, delete it',
            cancelButtonText: 'Cancel',
            borderRadius: '16px'
        }).then(function (result) {
            if (result.isConfirmed) {
                window.location.href = url;
            }
        });
    };
})();
