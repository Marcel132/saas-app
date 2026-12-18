export function getCookie(name: string) : string | null {
  const prefix = `${name}=`;
  const row = document.cookie
    .split('; ')
    .find((s) => s.startsWith(prefix));

    if(!row) return null;

    return decodeURIComponent(row.slice(prefix.length));
}
