document.addEventListener('DOMContentLoaded', () => {
    const params = new URLSearchParams(window.location.search);
    const keyword = params.get('keyword');

    if (keyword) {
        // Display the search term
        const resultsContainer = document.getElementById('results');
        resultsContainer.innerHTML = `<p class="results">Search Results for: <i>${keyword}</i></p>`;

        // Fetch search results based on the keyword
        fetch(`./api/search?keyword=${encodeURIComponent(keyword)}`)
            .then(response => response.json())
            .then(data => {
                // Process and display search results
                // For example:
                resultsContainer.innerHTML += data.results.map(item => `<p>${item.title}</p>`).join('');
            })
            .catch(error => {
                console.error('Error fetching search results:', error);
            });
    }
});

document.addEventListener('DOMContentLoaded', function () {
    const swiperWrapper = document.querySelector('.swiper-wrapper');
    const prevButton = document.querySelector('.navi-prev');
    const nextButton = document.querySelector('.navi-next');

    let currentIndex = 0;

    // Function to get the number of visible slides dynamically based on the screen width
    const getVisibleSlidesCount = () => {
        const swiperContainer = swiperWrapper.parentElement; // Assuming .swiper-wrapper is inside a container
        const containerWidth = swiperContainer.offsetWidth;
        const slideWidth = swiperWrapper.querySelector('.swiper-slide').offsetWidth + parseInt(getComputedStyle(swiperWrapper.querySelector('.swiper-slide')).marginRight, 10);

        return Math.floor(containerWidth / slideWidth); // Visible slides based on container size and slide width
    };

    // Function to move the slides based on the index
    const updateSliderPosition = () => {
        const slideWidth = swiperWrapper.querySelector('.swiper-slide').offsetWidth + parseInt(getComputedStyle(swiperWrapper.querySelector('.swiper-slide')).marginRight, 10);
        swiperWrapper.style.transform = `translateX(${-currentIndex * slideWidth}px)`;
    };

    // Update the swiper when resizing the window
    window.addEventListener('resize', () => {
        currentIndex = Math.min(currentIndex, swiperWrapper.children.length - getVisibleSlidesCount());
        updateSliderPosition();
    });

    // Event listener for "Next" button
    nextButton.addEventListener('click', () => {
        const totalSlides = swiperWrapper.children.length;
        const visibleSlides = getVisibleSlidesCount();
        if (currentIndex < totalSlides - visibleSlides) {
            currentIndex++;
            updateSliderPosition();
        }
    });

    // Event listener for "Previous" button
    prevButton.addEventListener('click', () => {
        if (currentIndex > 0) {
            currentIndex--;
            updateSliderPosition();
        }
    });

    // Initial setup
    updateSliderPosition();
});

document.getElementById("rateButton").addEventListener("click", function () {
    var ratingForm = document.getElementById("starRating");
    if (ratingForm.style.display === "none") {
        ratingForm.style.display = "block";
    } else {
        ratingForm.style.display = "none";
    }
});

const ratingInputs = document.querySelectorAll('input[name="rate"]');
const submitBtn = document.getElementById('submitBtn');

ratingInputs.forEach(input => {
    input.addEventListener('change', function () {
        submitBtn.disabled = false;
    });
});

function validateRating() {
    const isChecked = Array.from(ratingInputs).some(input => input.checked);

    if (!isChecked) {
        alert('Please select a rating before submitting.');
        return false;
    }

    return true;
}