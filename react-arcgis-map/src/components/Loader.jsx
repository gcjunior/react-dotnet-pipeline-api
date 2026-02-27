const Loader = ({ progress, loading }) => {
  if (!loading) return null;

  return (
    <div
      className="h-screen flex flex-col items-center justify-center bg-gray-50"
      style={{ width: "100vw", height: "100vh" }}
    >
      <h2 className="text-xl font-semibold text-gray-700">Loading Data...</h2>

      <div className="w-80 h-2 bg-gray-200 rounded-full mt-6 overflow-hidden">
        <div
          className="h-full bg-gradient-to-r from-blue-500 to-sky-400 transition-all duration-300 ease-out"
          style={{ width: `${progress}%` }}
        />
      </div>

      <p className="mt-4 text-sm text-gray-500">{progress}%</p>
    </div>
  );
};

export default Loader;
