// import React , { useState, useEffect} from "react";
// import axios from 'axios';

// function Products()
// {
//     const [products, setProduts ] = useState([]);

//     useEffect(() => {
//         fetchProducts();
//     }, []);

//     const fetchProducts = async () =>
//     {
//         try
//         {
//             const response = await axios.get('https://localhost:7209/api/products');
//             setProduts(response.data)
//         }
//         catch(error)
//         {
//             console.log("Error fetching products: ", error);
//         }
//     };
//     return
//     (
//         <>
//         <div>Product List</div><ul>
//             {products.map(products => (
//                 <li key={products.ProductId}>{products.ProductName} - ${products.ProductPrice}</li>
//             ))}
//         </ul></>
//     );
// }


// export default Products;

import React, { useState, useEffect } from "react";
import axios from "axios";

function Products() {
    const [products, setProducts] = useState([]);

    useEffect(() => {
        fetchProducts();
    }, []);

    const fetchProducts = async () => {
        try {
            const response = await axios.get("https://localhost:7209/api/Products");
            setProducts(response.data);
        } catch (error) {
            console.log("Error fetching products:", error);
        }
    };

    return (
        <>
            <div>Product List</div>
            <ul>
                {products.map(product => (
                    <li key={product.productId}>
                        {product.productName} - ${product.productPrice}
                    </li>
                ))}
            </ul>
        </>
    );
}

export default Products;
