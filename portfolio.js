// Two tiny helpers for the lightbox. Everything else is C#.
window.portfolio = {
  viewportSize: function () {
    return [window.innerWidth, window.innerHeight];
  },
  lockScroll: function (locked) {
    document.documentElement.style.overflow = locked ? 'hidden' : '';
    document.body.style.overflow = locked ? 'hidden' : '';
  }
};
