import { Dictionary } from "../../store/user/slice.ts";

export const l = (dictionary: Dictionary[] | null, key: string) => {
  return dictionary?.find((d) => d.key === key)?.value || key;
};
