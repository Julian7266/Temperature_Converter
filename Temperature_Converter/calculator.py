t = int(input("Enter first value: "))
i = int(input("Enter second value: "))
p = input("Select one of the operators listed below:\n Fd \n Add \n Sub \n Div \n Multi \n Expo \n mod")

if p =="Add":
    q = t + i
    print(f"Result: {q}")

elif p =="Sub":
    q = t - i
    print(f"Result: {q}")


elif p =="Div":
     q = t/i
     print(f"Result: {q}")


elif p =="Multi":
     q = t*i
     print(f"Result: {q}")


elif p =="Expo":
     q = t**i
     print(f"Result: {q}")

     
elif p =="mod":
     q = t%i
     print(f"Result: {q}")


elif p =="Fd":
     q = t//i
     print(f"Result: {q}")

else:
    print("Invalid operator")
