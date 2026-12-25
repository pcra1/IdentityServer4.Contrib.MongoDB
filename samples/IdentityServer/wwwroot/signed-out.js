// Moves on once the frame, and the app frames inside it, have loaded. The link on the page works without this.
document.getElementById('sign-out').addEventListener('load', () => {
  window.location.replace(document.getElementById('continue').href);
});
