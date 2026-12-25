mergeInto(LibraryManager.library,{
  CampusReady: function() { if (window.sameWayReady) window.sameWayReady(); },
  CampusSave: function(k,data) {
    try { localStorage.setItem(UTF8ToString(k),UTF8ToString(data)); return 1; } catch(e) { return 0; }
  },
  CampusRead: function(k) {
    var data='';
    try { data=localStorage.getItem(UTF8ToString(k))||''; } catch(e){}
    var n=lengthBytesUTF8(data)+1, ptr=_malloc(n);
    stringToUTF8(data,ptr,n);
    return ptr;
  },
  CampusFullscreen: function() {
    if (document.fullscreenElement) document.exitFullscreen().catch(function(){});
    else if(document.documentElement.requestFullscreen) document.documentElement.requestFullscreen().catch(function(){});
  }
});
