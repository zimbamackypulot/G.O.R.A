// The hero belongs to the landing page only.
if (location.pathname !== '/') document.getElementById('shell-hero').remove();

// Photo slots try .jpg, then .png, then stay as the "Add photo" label.
// Handled here because the security policy blocks inline onerror attributes.
document.addEventListener('error', function (e) {
    var img = e.target;
    if (!img.matches || !img.matches('img[data-fallback]')) return;
    if (img.src.endsWith('.jpg')) img.src = img.src.slice(0, -3) + 'png';
    else img.style.display = 'none';
}, true);

// Do not let another site show this page inside a frame to trick visitors into clicking.
if (window.top !== window.self) document.documentElement.style.display = 'none';
