<template>
  <div class="result ">
      <div class="card" >
        <h1>Your score is: {{calculateResult}}%</h1>
        <h5>Amount of correct answers: {{$store.state.result.amountCorrect}}</h5>
        <h6>The number of questions answered : {{$store.state.result.amountAnswered}}</h6>
        <div class="btn-container">
            <button class="btn card-btn" v-on:click="goHome">Go home</button>
            <button class="btn card-btn" v-on:click="goToDeck">Go to deck</button>
        </div>
      </div>

  </div>
</template>

<script>
export default {
    name: 'result',
    props: [],

    computed: {
        calculateResult(){
            let correct = this.$store.state.result.amountCorrect;
            let total = this.$store.state.result.amountAnswered;

            let average = correct/total;

            return (average.toFixed(2) * 100);
        }
    },
    methods:{
        goHome(){
            this.$router.push({name: "home"})

        },
        goToDeck(){
            this.$router.push({name: "getCardsByDeck", params: {id: this.$store.state.lastSessionStarted}})
        }
    }

}

</script>

<style scoped>

.result {
    height: 100vh;
    text-align: center;
    padding: 10em;
    height: fit-content;
    display: flex;
    justify-content: center;
}

button{
    font-weight:bold;
    margin:10px;
    
}
.btn-container{
    display:flex;
    flex-direction: row;
    justify-content: center;
}


</style>