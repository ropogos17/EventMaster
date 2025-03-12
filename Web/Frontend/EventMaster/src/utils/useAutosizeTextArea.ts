import React, { useEffect } from "react";

const useAutosizeTextArea = (
  textAreaRef: React.RefObject<HTMLTextAreaElement>,
  value: string,
) => {
  useEffect(() => {
    const el = textAreaRef.current;
    if (el) {
      el.style.height = "0px";
      el.style.height = `${Math.max(el.scrollHeight, 60)}px`;
    }
  }, [value, textAreaRef]);
};

export default useAutosizeTextArea;
