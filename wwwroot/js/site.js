(() =>
    {
    const initNavigationBar = () => 
        {
            const burgerMenu = document.querySelector("#burger");
            const navBar = document.querySelector("nav");
            let isMenuOpen = false;

            const openMenu = () =>
            {
                const navHeight = navBar.scrollHeight;
                navBar.style.height = `${navHeight}px`;
                burgerMenu?.classList.add("changeBurger");
                isMenuOpen = true;
            };

            const closeMenu = () =>
            {
                navBar.style.height = "0px";
                burgerMenu?.classList.remove("changeBurger");
                isMenuOpen = false;
            };

            const toggleMenu = () => 
            {
                isMenuOpen ? closeMenu() : openMenu();
            };

            if (burgerMenu && !burgerMenu.dataset.listenerAdded)
            {
                burgerMenu.addEventListener("click", toggleMenu);
                burgerMenu.dataset.listenerAdded = "true";
            }
        
            closeMenu();
        };

        const handleResize = () => 
        {
            const navBar = document.querySelector("nav");
            const isDesktop = window.innerWidth >= 720;

            if (isDesktop)
            {
                navBar.style.height = "auto";
            }
            else
            {
                navBar.style.height = "0px";
                initNavigationBar();
            }
        };
        
        const init = () =>
        {
            initNavigationBar();
            handleResize();
            window.addEventListener("resize", handleResize)
        };

        init();
})();

console.log(document.querySelector("#burger"), document.querySelector("nav"));