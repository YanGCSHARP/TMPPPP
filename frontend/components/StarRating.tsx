export default function StarRating({
  rating,
  max = 5,
  size = "text-lg",
}: {
  rating: number;
  max?: number;
  size?: string;
}) {
  return (
    <span className={`${size} inline-flex`} title={`${rating}/${max}`}>
      {Array.from({ length: max }, (_, i) => (
        <span key={i} className={i < rating ? "text-yellow-400" : "text-gray-300"}>
          ★
        </span>
      ))}
    </span>
  );
}
