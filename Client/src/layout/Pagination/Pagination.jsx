const Pagination = ({ currentPage, totalPages, onPageChange }) => {
    if (totalPages <= 1) { return null; }

    const pageNumbers = [];
    const countPagination = 8;
    let startPage;
    let endPage;

    if (totalPages <= countPagination) {
        startPage = 1;
        endPage = totalPages;
    } else if (currentPage <= countPagination - 4) {
        startPage = 1;
        endPage = countPagination;
    } else if (currentPage + 4 >= totalPages) {
        startPage = totalPages - (countPagination - 1);
        endPage = totalPages;
    } else {
        startPage = currentPage - (Math.floor(countPagination / 2) - 1);
        endPage = currentPage + (Math.floor(countPagination / 2) - 1);
    }

    for (let i = startPage; i <= endPage; i++) {
        pageNumbers.push(i);
    }

    return (
        <nav aria-label="Game list pagination">
            <ul className="pagination justify-content-center mt-4">
                <li className={`page-item ${currentPage === 1 ? "disabled" : ""}`}>
                    <button type="button" className="page-link" disabled={currentPage === 1} onClick={(event) => { onPageChange(currentPage - 1); event.currentTarget.blur(); }}>Previous</button>
                </li>

                {startPage > 1 && (
                    <>
                        <li className="page-item">
                            <button type="button" className="page-link" onClick={() => onPageChange(1)}>1</button>
                        </li>

                        {startPage > 2 && (
                            <li className="page-item disabled">
                                <span className="page-link">...</span>
                            </li>
                        )}
                    </>
                )}

                {pageNumbers.map((page) => (
                    <li key={page} className={`page-item ${currentPage === page ? "active" : ""}`}>
                        <button type="button" className="page-link" disabled={currentPage === page} onClick={(event) => { onPageChange(page); event.currentTarget.blur(); }}>{page}</button>
                    </li>
                ))}

                {endPage < totalPages && (
                    <>
                        {endPage < totalPages - 1 && (
                            <li className="page-item disabled">
                                <span className="page-link">...</span>
                            </li>
                        )}

                        <li className="page-item">
                            <button type="button" className="page-link" onClick={() => onPageChange(totalPages)}>{totalPages}</button>
                        </li>
                    </>
                )}

                <li className={`page-item ${currentPage === totalPages ? "disabled" : ""}`}>
                    <button type="button" className="page-link" disabled={currentPage === totalPages} onClick={(event) => { onPageChange(currentPage + 1); event.currentTarget.blur(); }}>Next</button>
                </li>
            </ul>
        </nav>
    );
};

export default Pagination;