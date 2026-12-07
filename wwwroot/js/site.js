let currentIndex = 0;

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

(function(){
    const prevBtn = document.getElementById("prevBtn");
    const nextBtn = document.getElementById("nextBtn");
    const slides = document.querySelector(".slides");

    const showSlide = (index) => {
    slides.style.transform = `translateX(-${index * 100}%)`;
    }

    const nextSlide = () => {
        currentIndex = (currentIndex + 1) % slides.children.length;
        showSlide(currentIndex);
    }

    const prevSlide = () => {
        currentIndex = (currentIndex - 1 + slides.children.length) % slides.children.length;
        showSlide(currentIndex);
    }
    
    prevBtn.addEventListener('click', prevSlide);
    nextBtn.addEventListener('click', nextSlide);

}());



