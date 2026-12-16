mergeInto(LibraryManager.library, {
  SquareShowCode: function (target, code) {
    window.squareShowCode(UTF8ToString(target), UTF8ToString(code), function (name, value) {
      SendMessage(name, 'CloseCode', value);
    });
  }
});
