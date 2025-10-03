foundPrime1 = true

        let foundPrime2 = false;

        //If it is a prime piece, perform the same step to find the second prime piece
        let divisionResult = n / i;

        for(let j = 2; divisionResult /2; j++)
        {
            let remainder2 = n % j;

            if(remainder2 != 0) 
            {
                continue;
            }
        }

        