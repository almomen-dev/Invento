(function () {
    const sidebarMenu = document.getElementById('sidebarMenu');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const mainContent = document.getElementById('mainContent');
    const footerContent = document.getElementById('footerContent');
    const storageKey = 'sidebar-collapsed';

    if (!sidebarMenu || !sidebarToggle || !mainContent || !footerContent) {
        return;
    }

    function collapseSidebar() {
        sidebarMenu.classList.add('collapsed');
        mainContent.classList.add('sidebar-collapsed');
        footerContent.classList.add('sidebar-collapsed');
        sidebarToggle.innerHTML = '<i class="bi bi-list"></i>';
        localStorage.setItem(storageKey, 'true');
    }

    function expandSidebar() {
        sidebarMenu.classList.remove('collapsed');
        mainContent.classList.remove('sidebar-collapsed');
        footerContent.classList.remove('sidebar-collapsed');
        sidebarToggle.innerHTML = '<i class="bi bi-x-lg"></i>';
        localStorage.setItem(storageKey, 'false');
    }

    function initializeSidebar() {
        const isCollapsed = localStorage.getItem(storageKey) === 'true';
        if (isCollapsed) {
            collapseSidebar();
            return;
        }

        expandSidebar();
    }

    function handleMobileResize() {
        const isMobile = window.innerWidth <= 768;
        if (!isMobile) {
            sidebarMenu.classList.remove('mobile-open');
            return;
        }

        if (!sidebarMenu.classList.contains('collapsed')) {
            sidebarMenu.classList.add('mobile-open');
        }
    }

    sidebarToggle.addEventListener('click', function (event) {
        event.preventDefault();

        if (sidebarMenu.classList.contains('collapsed')) {
            expandSidebar();

            if (window.innerWidth <= 768) {
                sidebarMenu.classList.add('mobile-open');
            }

            return;
        }

        collapseSidebar();
        sidebarMenu.classList.remove('mobile-open');
    });

    document.querySelectorAll('.sidebar-link').forEach(function (link) {
        link.addEventListener('click', function () {
            if (window.innerWidth <= 768) {
                sidebarMenu.classList.remove('mobile-open');
            }
        });
    });

    window.addEventListener('resize', handleMobileResize);

    initializeSidebar();
    handleMobileResize();
})();
