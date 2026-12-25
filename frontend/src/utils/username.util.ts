/** Normalizes employee ID / username input by trimming whitespace and uppercasing. */
export function normalizeUserId(value: string): string {
  return value.trim().toUpperCase();
}
