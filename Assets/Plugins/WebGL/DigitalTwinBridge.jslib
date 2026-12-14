mergeInto(LibraryManager.library, {
  SendCameraFeedToWeb: function (cameraIdPtr) {
    var cameraId = UTF8ToString(cameraIdPtr);
    window.dispatchEvent(new CustomEvent("ON_CameraFeed_CLICK", {
      detail: { cameraId: cameraId }
    }));
  }
});
